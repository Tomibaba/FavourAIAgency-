# Favor Odebisi Agency setup

## 1. Supabase

1. Create a project at [Supabase](https://supabase.com).
2. In **Authentication → Providers**, enable Email/Password. Do not enable public registration if it is not needed.
3. In **Authentication → Users**, create the agency owner's admin user. The email and password created there are the credentials for `/admin/login`.
4. Open **SQL Editor** and run the following SQL:

```sql
create table public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  is_admin boolean not null default false,
  created_at timestamptz not null default now()
);

create table public.videos (
  id uuid primary key default gen_random_uuid(),
  title text not null,
  description text,
  category text not null check (category in ('Brand','Product','Personal Branding','Advertisement','Social Media','Promotional','Cinematic','Other')),
  video_url text not null,
  video_public_id text,
  thumbnail_url text not null,
  thumbnail_public_id text,
  status text not null default 'draft' check (status in ('draft','published')),
  display_order integer not null default 0,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);

alter table public.profiles enable row level security;
alter table public.videos enable row level security;

create function public.is_admin() returns boolean language sql stable security definer set search_path = public as $$
  select exists(select 1 from public.profiles where id = auth.uid() and is_admin = true);
$$;

create policy "admin reads own profile" on public.profiles for select to authenticated using (id = auth.uid());
create policy "public reads published videos" on public.videos for select using (status = 'published' or public.is_admin());
create policy "admin inserts videos" on public.videos for insert to authenticated with check (public.is_admin());
create policy "admin updates videos" on public.videos for update to authenticated using (public.is_admin()) with check (public.is_admin());
create policy "admin deletes videos" on public.videos for delete to authenticated using (public.is_admin());
```

5. Copy the new user's UUID from Authentication → Users, then run:

```sql
insert into public.profiles (id, is_admin) values ('PASTE-ADMIN-USER-UUID', true);
```

6. Copy **Project URL** and the public **anon key** from Settings → API.

## 2. Cloudinary

1. Create a Cloudinary account and copy its **cloud name**.
2. Go to Settings → Upload → Upload presets and create an **unsigned** preset.
3. Restrict formats to `mp4, webm, jpg, jpeg, png, webp` and choose an appropriate upload size limit.
4. Copy only the cloud name and unsigned preset name. Never put Cloudinary API Secret into this React project.

## 3. Local environment

Copy `Frontend/.env.example` to `Frontend/.env.local` and fill in:

```text
VITE_SUPABASE_URL=
VITE_SUPABASE_ANON_KEY=
VITE_CLOUDINARY_CLOUD_NAME=
VITE_CLOUDINARY_UPLOAD_PRESET=
```

Run `npm install` and `npm run dev` from `Frontend`.

## 4. Admin login

Open `https://YOUR-DOMAIN.com/admin/login`.

- **Admin email:** the user created in Supabase → Authentication → Users.
- **Admin password:** the password assigned when that user was created.

There are no credentials stored in this project.

## 5. Vercel

Set the Root Directory to `Frontend`. Add the same four environment variables in Project Settings → Environment Variables, then redeploy. No server or database credentials belong in Vercel frontend variables.

## Cloudinary deletion note

The dashboard deletes the Supabase metadata record. Secure Cloudinary asset deletion requires server-side credentials; use Cloudinary Media Library or a future serverless cleanup endpoint for that operation. Never add the API secret to browser code.

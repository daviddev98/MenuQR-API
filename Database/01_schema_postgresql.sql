CREATE EXTENSION IF NOT EXISTS "pgcrypto";

CREATE TABLE IF NOT EXISTS public.users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    full_name TEXT NOT NULL CHECK (char_length(trim(full_name)) >= 2),
    email TEXT NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    avatar_url TEXT,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.restaurants (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    owner_id UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    name TEXT NOT NULL CHECK (char_length(trim(name)) >= 2),
    slug TEXT NOT NULL UNIQUE CHECK (slug ~ '^[a-z0-9]+(?:-[a-z0-9]+)*$'),
    description TEXT NOT NULL DEFAULT '',
    cuisine_type TEXT NOT NULL DEFAULT '',
    logo_url TEXT NOT NULL DEFAULT '',
    cover_url TEXT NOT NULL DEFAULT '',
    primary_color TEXT NOT NULL DEFAULT '#EA580C' CHECK (primary_color ~ '^#[0-9A-Fa-f]{6}$'),
    currency_code CHAR(3) NOT NULL DEFAULT 'HNL',
    currency_symbol TEXT NOT NULL DEFAULT 'L',
    phone TEXT NOT NULL DEFAULT '',
    whatsapp TEXT NOT NULL DEFAULT '',
    address TEXT NOT NULL DEFAULT '',
    opening_hours TEXT NOT NULL DEFAULT '',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.menu_categories (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    restaurant_id UUID NOT NULL REFERENCES public.restaurants(id) ON DELETE CASCADE,
    name TEXT NOT NULL CHECK (char_length(trim(name)) >= 1),
    description TEXT NOT NULL DEFAULT '',
    sort_order INTEGER NOT NULL DEFAULT 0 CHECK (sort_order >= 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_menu_categories_restaurant_name UNIQUE (restaurant_id, name),
    -- Garantiza que menu_items solo referencie categorias del mismo restaurante
    CONSTRAINT uq_menu_categories_id_restaurant UNIQUE (id, restaurant_id)
);

CREATE TABLE IF NOT EXISTS public.menu_items (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    restaurant_id UUID NOT NULL REFERENCES public.restaurants(id) ON DELETE CASCADE,
    category_id UUID NOT NULL,
    name TEXT NOT NULL CHECK (char_length(trim(name)) >= 1),
    description TEXT NOT NULL DEFAULT '',
    price NUMERIC(10, 2) NOT NULL CHECK (price >= 0),
    image_url TEXT NOT NULL DEFAULT '',
    is_available BOOLEAN NOT NULL DEFAULT TRUE,
    is_featured BOOLEAN NOT NULL DEFAULT FALSE,
    prep_time_minutes INTEGER CHECK (prep_time_minutes IS NULL OR prep_time_minutes > 0),
    sort_order INTEGER NOT NULL DEFAULT 0 CHECK (sort_order >= 0),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_menu_items_category_same_restaurant
        FOREIGN KEY (category_id, restaurant_id)
        REFERENCES public.menu_categories(id, restaurant_id)
        ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS public.dietary_tags (
    id SMALLSERIAL PRIMARY KEY,
    code TEXT NOT NULL UNIQUE CHECK (code ~ '^[a-z0-9_]+$'),
    label TEXT NOT NULL,
    color TEXT NOT NULL DEFAULT '#16A34A' CHECK (color ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE TABLE IF NOT EXISTS public.menu_item_tags (
    menu_item_id UUID NOT NULL REFERENCES public.menu_items(id) ON DELETE CASCADE,
    tag_id SMALLINT NOT NULL REFERENCES public.dietary_tags(id) ON DELETE CASCADE,
    PRIMARY KEY (menu_item_id, tag_id)
);

CREATE TABLE IF NOT EXISTS public.qr_configs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    restaurant_id UUID NOT NULL UNIQUE REFERENCES public.restaurants(id) ON DELETE CASCADE,
    label TEXT NOT NULL DEFAULT 'Menú Principal',
    table_number TEXT NOT NULL DEFAULT '',
    fg_color TEXT NOT NULL DEFAULT '#1C1917' CHECK (fg_color ~ '^#[0-9A-Fa-f]{6}$'),
    bg_color TEXT NOT NULL DEFAULT '#FFFFFF' CHECK (bg_color ~ '^#[0-9A-Fa-f]{6}$'),
    include_frame BOOLEAN NOT NULL DEFAULT TRUE,
    frame_text TEXT NOT NULL DEFAULT 'Escanea para ver nuestro menú',
    scan_count BIGINT NOT NULL DEFAULT 0 CHECK (scan_count >= 0),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Registro inmutable de eventos de dominio emitidos por el API C#
CREATE TABLE IF NOT EXISTS public.audit_events (
    id BIGSERIAL PRIMARY KEY,
    event_type TEXT NOT NULL,
    actor_user_id UUID REFERENCES public.users(id) ON DELETE SET NULL,
    restaurant_id UUID REFERENCES public.restaurants(id) ON DELETE SET NULL,
    entity_id TEXT,
    payload JSONB NOT NULL DEFAULT '{}'::jsonb,
    occurred_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_users_email_lower ON public.users (lower(email));
CREATE INDEX IF NOT EXISTS idx_restaurants_owner_id ON public.restaurants (owner_id);
CREATE INDEX IF NOT EXISTS idx_restaurants_slug_active ON public.restaurants (slug) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_menu_categories_restaurant_order ON public.menu_categories (restaurant_id, sort_order);
CREATE INDEX IF NOT EXISTS idx_menu_items_restaurant_id ON public.menu_items (restaurant_id);
CREATE INDEX IF NOT EXISTS idx_menu_items_category_order ON public.menu_items (category_id, sort_order);
CREATE INDEX IF NOT EXISTS idx_menu_items_available ON public.menu_items (restaurant_id, is_available) WHERE is_available = TRUE;
CREATE INDEX IF NOT EXISTS idx_menu_item_tags_tag_id ON public.menu_item_tags (tag_id);
CREATE INDEX IF NOT EXISTS idx_audit_events_restaurant_date ON public.audit_events (restaurant_id, occurred_at DESC);

CREATE OR REPLACE FUNCTION public.set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_users_updated_at ON public.users;
CREATE TRIGGER trg_users_updated_at BEFORE UPDATE ON public.users FOR EACH ROW EXECUTE FUNCTION public.set_updated_at();

DROP TRIGGER IF EXISTS trg_restaurants_updated_at ON public.restaurants;
CREATE TRIGGER trg_restaurants_updated_at BEFORE UPDATE ON public.restaurants FOR EACH ROW EXECUTE FUNCTION public.set_updated_at();

DROP TRIGGER IF EXISTS trg_menu_categories_updated_at ON public.menu_categories;
CREATE TRIGGER trg_menu_categories_updated_at BEFORE UPDATE ON public.menu_categories FOR EACH ROW EXECUTE FUNCTION public.set_updated_at();

DROP TRIGGER IF EXISTS trg_menu_items_updated_at ON public.menu_items;
CREATE TRIGGER trg_menu_items_updated_at BEFORE UPDATE ON public.menu_items FOR EACH ROW EXECUTE FUNCTION public.set_updated_at();

DROP TRIGGER IF EXISTS trg_qr_configs_updated_at ON public.qr_configs;
CREATE TRIGGER trg_qr_configs_updated_at BEFORE UPDATE ON public.qr_configs FOR EACH ROW EXECUTE FUNCTION public.set_updated_at();

CREATE OR REPLACE FUNCTION public.fn_increment_qr_scan(p_restaurant_slug TEXT)
RETURNS BIGINT
LANGUAGE plpgsql
AS $$
DECLARE
    v_new_count BIGINT;
BEGIN
    UPDATE public.qr_configs qc
    SET scan_count = qc.scan_count + 1
    FROM public.restaurants r
    WHERE qc.restaurant_id = r.id
      AND r.slug = p_restaurant_slug
      AND r.is_active = TRUE
    RETURNING qc.scan_count INTO v_new_count;

    RETURN COALESCE(v_new_count, 0);
END;
$$;

INSERT INTO public.dietary_tags (code, label, color)
VALUES
    ('vegetarian', 'Vegetariano', '#16A34A'),
    ('vegan', 'Vegano', '#15803D'),
    ('spicy', 'Picante', '#DC2626'),
    ('gluten_free', 'Sin Gluten', '#D97706'),
    ('chef_pick', 'Recomendado', '#7C3AED'),
    ('dairy_free', 'Sin Lácteos', '#0284C7')
ON CONFLICT (code) DO NOTHING;

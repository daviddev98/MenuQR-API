-- =============================================================================
-- 03_seed_and_test_queries.sql
-- Datos de prueba + consultas de verificacion para ejecutar en DBeaver
-- =============================================================================

DO $$
DECLARE
    v_user_id UUID;
    v_rest_brasa UUID;
    v_rest_cafe UUID;
    v_cat_entradas UUID;
    v_cat_cortes UUID;
    v_cat_cafe UUID;
    v_item_anafre UUID;
    v_item_puyazo UUID;
    v_item_latte UUID;
    v_tag_chef SMALLINT;
    v_tag_gf SMALLINT;
    v_tag_veg SMALLINT;
BEGIN
    INSERT INTO public.users (full_name, email, password_hash)
    VALUES ('Carlos Mendoza', 'admin@menuqr.demo', 'DEMO_SEED_REPLACE_VIA_API_REGISTER')
    ON CONFLICT (email) DO UPDATE SET full_name = EXCLUDED.full_name
    RETURNING id INTO v_user_id;

    SELECT id INTO v_tag_chef FROM public.dietary_tags WHERE code = 'chef_pick';
    SELECT id INTO v_tag_gf FROM public.dietary_tags WHERE code = 'gluten_free';
    SELECT id INTO v_tag_veg FROM public.dietary_tags WHERE code = 'vegetarian';

    INSERT INTO public.restaurants (
        owner_id, name, slug, description, cuisine_type,
        primary_color, currency_code, currency_symbol,
        phone, whatsapp, address, opening_hours, is_active
    ) VALUES (
        v_user_id,
        'La Brasa Catracha',
        'la-brasa-catracha',
        'Parrilla contemporánea con ingredientes locales y cortes al carbón.',
        'Parrilla & Cocina Hondureña',
        '#EA580C', 'HNL', 'L',
        '+504 2234-8910', '+504 9988-1122',
        'Blvd. Morazán, Tegucigalpa',
        'Lun - Dom: 11:30 AM - 10:00 PM',
        TRUE
    )
    ON CONFLICT (slug) DO UPDATE SET name = EXCLUDED.name
    RETURNING id INTO v_rest_brasa;

    INSERT INTO public.restaurants (
        owner_id, name, slug, description, cuisine_type,
        primary_color, currency_code, currency_symbol,
        phone, whatsapp, address, opening_hours, is_active
    ) VALUES (
        v_user_id,
        'Café Altura & Masa',
        'cafe-altura-masa',
        'Café de especialidad de Marcala y panadería artesanal.',
        'Café & Panadería',
        '#0F766E', 'HNL', 'L',
        '+504 2239-4411', '+504 9876-5432',
        'Col. Palmira, Tegucigalpa',
        'Lun - Sáb: 7:00 AM - 7:30 PM',
        TRUE
    )
    ON CONFLICT (slug) DO UPDATE SET name = EXCLUDED.name
    RETURNING id INTO v_rest_cafe;

    INSERT INTO public.menu_categories (restaurant_id, name, description, sort_order)
    VALUES (v_rest_brasa, 'Entradas para Compartir', 'Para abrir el apetito', 1)
    ON CONFLICT (restaurant_id, name) DO UPDATE SET sort_order = EXCLUDED.sort_order
    RETURNING id INTO v_cat_entradas;

    INSERT INTO public.menu_categories (restaurant_id, name, description, sort_order)
    VALUES (v_rest_brasa, 'Cortes a la Brasa', 'Al carbón', 2)
    ON CONFLICT (restaurant_id, name) DO UPDATE SET sort_order = EXCLUDED.sort_order
    RETURNING id INTO v_cat_cortes;

    INSERT INTO public.menu_categories (restaurant_id, name, description, sort_order)
    VALUES (v_rest_cafe, 'Café de Especialidad', 'Granos de altura', 1)
    ON CONFLICT (restaurant_id, name) DO UPDATE SET sort_order = EXCLUDED.sort_order
    RETURNING id INTO v_cat_cafe;

    IF NOT EXISTS (SELECT 1 FROM public.menu_items WHERE restaurant_id = v_rest_brasa AND name = 'Anafre de Frijoles y Quesillo') THEN
        INSERT INTO public.menu_items (restaurant_id, category_id, name, description, price, is_available, is_featured, prep_time_minutes, sort_order)
        VALUES (v_rest_brasa, v_cat_entradas, 'Anafre de Frijoles y Quesillo', 'Frijoles rojos volteados con quesillo fundido y chorizo.', 195.00, TRUE, TRUE, 12, 1)
        RETURNING id INTO v_item_anafre;

        INSERT INTO public.menu_item_tags (menu_item_id, tag_id) VALUES (v_item_anafre, v_tag_chef) ON CONFLICT DO NOTHING;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM public.menu_items WHERE restaurant_id = v_rest_brasa AND name = 'Puyazo Importado 12 oz') THEN
        INSERT INTO public.menu_items (restaurant_id, category_id, name, description, price, is_available, is_featured, prep_time_minutes, sort_order)
        VALUES (v_rest_brasa, v_cat_cortes, 'Puyazo Importado 12 oz', 'Corte jugoso a la parrilla con chimichurri y tajadas.', 485.00, TRUE, TRUE, 22, 1)
        RETURNING id INTO v_item_puyazo;

        INSERT INTO public.menu_item_tags (menu_item_id, tag_id) VALUES
            (v_item_puyazo, v_tag_chef),
            (v_item_puyazo, v_tag_gf)
        ON CONFLICT DO NOTHING;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM public.menu_items WHERE restaurant_id = v_rest_cafe AND name = 'Latte de Cardamomo y Miel') THEN
        INSERT INTO public.menu_items (restaurant_id, category_id, name, description, price, is_available, is_featured, prep_time_minutes, sort_order)
        VALUES (v_rest_cafe, v_cat_cafe, 'Latte de Cardamomo y Miel', 'Doble espresso de Marcala con leche vaporizada y miel.', 115.00, TRUE, TRUE, 5, 1)
        RETURNING id INTO v_item_latte;

        INSERT INTO public.menu_item_tags (menu_item_id, tag_id) VALUES
            (v_item_latte, v_tag_veg),
            (v_item_latte, v_tag_chef)
        ON CONFLICT DO NOTHING;
    END IF;

    INSERT INTO public.qr_configs (restaurant_id, label, fg_color, bg_color, include_frame, frame_text, scan_count)
    VALUES (v_rest_brasa, 'Menú Principal', '#1C1917', '#FFFFFF', TRUE, 'Escanea para ver el menú', 142)
    ON CONFLICT (restaurant_id) DO NOTHING;

    INSERT INTO public.qr_configs (restaurant_id, label, fg_color, bg_color, include_frame, frame_text, scan_count)
    VALUES (v_rest_cafe, 'Barra y Mesas', '#0F766E', '#FFFFFF', TRUE, 'Escanea para ver el menú', 89)
    ON CONFLICT (restaurant_id) DO NOTHING;
END $$;

-- =============================================================================
-- CONSULTAS DE PRUEBA (selecciona y ejecuta cada consulta en DBeaver)
-- =============================================================================

-- 1. Verificar resumen por restaurante usando la vista vw_restaurant_summary
SELECT * FROM public.vw_restaurant_summary;

-- 2. Consultar carta completa de un restaurante por slug con sus etiquetas (JOIN M:N)
SELECT
    r.name AS restaurante,
    c.name AS categoria,
    i.name AS platillo,
    i.price AS precio,
    i.is_available AS disponible,
    COALESCE(array_agg(dt.label ORDER BY dt.label) FILTER (WHERE dt.id IS NOT NULL), '{}') AS etiquetas
FROM public.restaurants r
JOIN public.menu_categories c ON c.restaurant_id = r.id
JOIN public.menu_items i ON i.category_id = c.id AND i.restaurant_id = r.id
LEFT JOIN public.menu_item_tags mit ON mit.menu_item_id = i.id
LEFT JOIN public.dietary_tags dt ON dt.id = mit.tag_id
WHERE r.slug = 'la-brasa-catracha'
GROUP BY r.name, c.sort_order, c.name, i.sort_order, i.name, i.price, i.is_available
ORDER BY c.sort_order, i.sort_order;

-- 3. Probar la funcion almacenada de incremento de escaneo QR
SELECT public.fn_increment_qr_scan('la-brasa-catracha') AS nuevo_total_escaneos;

-- 4. Consultar eventos de auditoria emitidos por el API C#
SELECT id, event_type, entity_id, payload, occurred_at
FROM public.audit_events
ORDER BY occurred_at DESC
LIMIT 20;

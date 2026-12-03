CREATE OR REPLACE VIEW public.vw_restaurant_summary AS
SELECT
    r.id,
    r.owner_id,
    r.name,
    r.slug,
    r.is_active,
    COUNT(DISTINCT c.id) AS total_categories,
    COUNT(DISTINCT i.id) AS total_items,
    COUNT(DISTINCT i.id) FILTER (WHERE i.is_available = TRUE) AS available_items,
    COALESCE(q.scan_count, 0) AS scan_count
FROM public.restaurants r
LEFT JOIN public.menu_categories c ON c.restaurant_id = r.id
LEFT JOIN public.menu_items i ON i.restaurant_id = r.id
LEFT JOIN public.qr_configs q ON q.restaurant_id = r.id
GROUP BY r.id, q.scan_count;

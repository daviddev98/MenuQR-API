# Guía paso a paso en DBeaver + PostgreSQL (API C#)

## 1. Conectar DBeaver a PostgreSQL

1. Abre **DBeaver** → clic en **Nueva conexión** (`+`) → elige **PostgreSQL**.
2. Completa los datos de tu servidor local:
   - **Host:** `localhost`
   - **Port:** `5432`
   - **Database:** `postgres`
   - **Username:** `postgres`
   - **Password:** tu contraseña de PostgreSQL
3. Haz clic en **Probar conexión** y luego **Finalizar**.
4. Crea la base de datos del proyecto: clic derecho en **Databases** → **Create New Database** → nombre: `menuqr_db` → **OK**.
5. Abre un **SQL Editor** en `menuqr_db` (clic derecho en `menuqr_db` → **SQL Editor → New SQL Script**).

---

## 2. Ejecutar los scripts en orden en DBeaver

Abre cada archivo (**File → Open File...**) y ejecútalo completo con **`Alt + X`** (*Execute SQL Script*):

| Orden | Archivo | Qué crea |
| :--- | :--- | :--- |
| 1 | `api/Database/01_schema_postgresql.sql` | 8 tablas normalizadas (`users`, `restaurants`, `menu_categories`, `menu_items`, `dietary_tags`, `menu_item_tags`, `qr_configs`, `audit_events`), llaves compuestas, restricciones `CHECK`, 9 índices, triggers `updated_at`, función `fn_increment_qr_scan` y catálogo `dietary_tags`. |
| 2 | `api/Database/02_views_postgresql.sql` | Vista `vw_restaurant_summary` con conteo de categorías, platillos, disponibilidad y escaneos QR. |
| 3 | `api/Database/03_seed_and_test_queries.sql` | Inserta datos de prueba idempotentes + 4 consultas SQL de verificación para ejecutar línea por línea (`Ctrl + Enter`). |

---

## 3. Verificar en DBeaver que todos los objetos se crearon

Refresca (`F5`) `menuqr_db → Schemas → public`:
- **Tables (8):** `audit_events`, `dietary_tags`, `menu_categories`, `menu_item_tags`, `menu_items`, `qr_configs`, `restaurants`, `users`
- **Views (1):** `vw_restaurant_summary`
- **Functions (2):** `fn_increment_qr_scan`, `set_updated_at`

Consulta rápida de verificación:

```sql
SELECT table_type, table_name
FROM information_schema.tables
WHERE table_schema = 'public'
ORDER BY table_type, table_name;
```

---

## 4. Conectar y ejecutar el API en C# desde Visual Studio

1. Abre `api/MenuQr.Api.sln` en **Visual Studio**.
2. Edita `api/appsettings.json` (o **Manage User Secrets**) con la contraseña real de tu PostgreSQL:
   ```json
   "ConnectionStrings": {
     "Postgres": "Host=localhost;Port=5432;Database=menuqr_db;Username=postgres;Password=TU_PASSWORD"
   }
   ```
3. Presiona **`F5`** para iniciar el API:
   - Health check PostgreSQL: `http://localhost:5050/health`
   - Swagger UI: `http://localhost:5050/swagger`
4. Revisa el registro automático de eventos de dominio en DBeaver:
   ```sql
   SELECT id, event_type, entity_id, payload, occurred_at
   FROM public.audit_events
   ORDER BY occurred_at DESC;
   ```

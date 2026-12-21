# SSL certificates

Place your TLS certificate files here:

- `fullchain.pem` — certificate + intermediate chain
- `privkey.pem` — private key

This directory is mounted into the nginx container at `/etc/nginx/ssl`.

## Enabling HTTPS

1. Copy certificates into this folder (names must match above).
2. Disable HTTP config: mv nginx/conf.d/http.conf nginx/conf.d/http.conf.disabled
3. Enable HTTPS config: cp nginx/conf.d/https.conf.example nginx/conf.d/https.conf
Then edit `server_name` to match your domain.
4. Set `COOKIE_SECURE=true` in `.env`.
5. Restart nginx:
docker compose restart nginx
Or rebuild for production:
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d --build

## Generating a self-signed certificate (dev only)

```bash
openssl req -x509 -nodes -days 365 -newkey rsa:2048 \
-keyout nginx/ssl/privkey.pem \
-out nginx/ssl/fullchain.pem \
-subj "/CN=localhost"
Do NOT use self-signed certificates in production.

---



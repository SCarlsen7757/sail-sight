# Multi-stage Dockerfile for the Next.js SailSight web app.
FROM node:26.15.0-alpine@sha256:86e5f875d14818ce8131f24a3e8936c20694140045b8f03b645e60534852424e AS deps
WORKDIR /app
COPY package.json package-lock.json* ./
COPY vendor ./vendor
RUN npm ci

FROM node:26.15.0-alpine@sha256:86e5f875d14818ce8131f24a3e8936c20694140045b8f03b645e60534852424e AS builder
WORKDIR /app
COPY --from=deps /app/node_modules ./node_modules
COPY --from=deps /app/vendor ./vendor
COPY . .
ENV NEXT_TELEMETRY_DISABLED=1
# No API keys are baked in here — the image ships keyless and reads CARTO_API_KEY
# from the container environment at request time (src/app/api/config/route.ts).
RUN npm run build

FROM node:26.15.0-alpine@sha256:86e5f875d14818ce8131f24a3e8936c20694140045b8f03b645e60534852424e AS runner
RUN apk add --no-cache 'busybox>=1.38.0-r12' 'busybox-binsh>=1.38.0-r12' 'ssl_client>=1.38.0-r12' 'libcrypto3>=3.5.10-r0' 'libssl3>=3.5.10-r0' 'musl>=1.2.6-r3' 'musl-utils>=1.2.6-r3' 'zlib>=1.3.2-r1'
# Runtime starts through node directly; npm's bundled dependencies are unnecessary.
RUN rm -rf /usr/local/lib/node_modules/npm /usr/local/bin/npm /usr/local/bin/npx
WORKDIR /app
ENV NODE_ENV=production
ENV NEXT_TELEMETRY_DISABLED=1
ENV PORT=3000
ENV HOSTNAME=0.0.0.0
RUN addgroup -g 1001 -S nodejs && adduser -S -u 1001 -G nodejs nextjs
COPY --from=builder --chown=nextjs:nodejs /app/.next/standalone ./
COPY --from=builder --chown=nextjs:nodejs /app/.next/static ./.next/static
COPY --from=builder --chown=nextjs:nodejs /app/public ./public
COPY --chown=nextjs:nodejs entry-server.mjs ./
USER nextjs
EXPOSE 3000
CMD ["node", "entry-server.mjs"]

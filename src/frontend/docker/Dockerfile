# Stage 1: Build the webpack
FROM node:20.11.1 AS build

WORKDIR /app
COPY . .

RUN npm install
RUN npm run build

# Stage 2: Launch with NGINX
FROM nginx:alpine3.20

COPY --from=build app/dist/primebox /usr/share/nginx/html
COPY docker/nginx.conf etc/nginx/conf.d/default.conf

CMD ["nginx", "-g", "daemon off;"]

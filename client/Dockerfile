# Use the ultra-lightweight Alpine Linux version of NGINX (~40 MB)
FROM nginx:alpine

# Copy our static HTML file into NGINX's default web root folder
COPY . /usr/share/nginx/html

# Document that this container serves web pages on port 80
EXPOSE 80

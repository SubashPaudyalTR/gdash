# Stage 1: Build the Angular application
FROM node:20-alpine AS build

WORKDIR /app

# Copy package files and install dependencies
COPY package*.json ./
RUN npm install

# Copy the rest of the application code
COPY . .

# Build the application
RUN npm run build

# Stage 2: Serve the application
FROM node:20-alpine

WORKDIR /app

# Copy the built application from the build stage
COPY --from=build /app/dist/frontend ./dist/frontend

# Expose the port the app runs on (default Angular SSR is 4000)
EXPOSE 4000

# Set environment variables
ENV NODE_ENV=production
ENV PORT=4000

# Set the entry point to run the SSR server
CMD ["node", "dist/frontend/server/server.mjs"]


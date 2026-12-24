import type {NextConfig} from "next";
import ts from "typescript";
import protocol = ts.server.protocol;
import {hostname} from "node:os";

const nextConfig: NextConfig = {
    output: 'standalone',
    /* config options here */
    logging: {
        fetches: {
            fullUrl: true,
        }
    },
    images: {
        remotePatterns: [
            {protocol: 'https', hostname: 'cdn.pixabay.com'},
            {protocol: 'https', hostname: 'thumb.wikimedia.org'},
            {protocol: 'https', hostname: 'loremflicker.com'},
            {protocol: 'https', hostname: 'images.pexels.com'}
        ]
    },
    cacheComponents: true,
    partialPrefetching: true,
    reactCompiler: true,
    turbopack: {
        rules: {
            "*.css": {
                loaders: ["@tailwindcss/turbopack"],
                as: "*.css",
            },
        },
    },
};

export default nextConfig;

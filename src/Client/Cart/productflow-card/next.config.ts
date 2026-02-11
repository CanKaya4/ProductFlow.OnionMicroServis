import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  basePath: '/cart',
  output: 'standalone', 
  images: {
    remotePatterns: [
      {
        protocol: 'https',
        hostname: 'images.pexels.com',
        pathname: '/**',
      },
    ],
  },
};

export default nextConfig;
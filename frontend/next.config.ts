import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  cacheComponents: true,
  partialPrefetching: true,
  agentRules: false,
  experimental: {
    agentUpgrade: false,
  },
  async rewrites() {
    const boardApiUrl = process.env.BOARD_API_URL ?? "http://127.0.0.1:5080";
    return [
      {
        source: "/api/:path*",
        destination: `${boardApiUrl}/api/:path*`,
      },
    ];
  },
};

export default nextConfig;

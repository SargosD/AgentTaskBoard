import { afterEach, describe, expect, test, vi } from "vitest";
import nextConfig from "./next.config";

describe("api rewrite", () => {
  afterEach(() => {
    vi.unstubAllEnvs();
  });

  test("proxies /api to the local backend by default", async () => {
    vi.stubEnv("BOARD_API_URL", undefined);

    const rewrites = await nextConfig.rewrites?.();

    expect(rewrites).toEqual([
      {
        source: "/api/:path*",
        destination: "http://127.0.0.1:5080/api/:path*",
      },
    ]);
  });

  test("proxies /api to BOARD_API_URL when it is set", async () => {
    vi.stubEnv("BOARD_API_URL", "http://board.test:9000");

    const rewrites = await nextConfig.rewrites?.();

    expect(rewrites).toEqual([
      {
        source: "/api/:path*",
        destination: "http://board.test:9000/api/:path*",
      },
    ]);
  });
});

import type { Metadata } from "next";
import type { ReactNode } from "react";
import { QueryProvider } from "../shared/providers/QueryProvider";
import "./globals.css";

export const metadata: Metadata = {
  title: "Agent Task Board",
  description: "Board of the tasks an AI agent is working on",
};

export default function RootLayout({
  children,
}: Readonly<{ children: ReactNode }>) {
  return (
    <html lang="en">
      <body>
        <QueryProvider>{children}</QueryProvider>
      </body>
    </html>
  );
}

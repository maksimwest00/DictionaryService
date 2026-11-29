"use client";

import { SidebarInset, SidebarProvider } from "@/shared/ui/shadcn/sidebar";
import { cn } from "cn";
import { Header } from "@/widgets/header";
import { SideBar } from "@/widgets/sidebar";
import { Toaster } from "@/shared/ui/shadcn/sonner";

type AppShellProps = {
  children: React.ReactNode;
  contentClassName?: string;
};

export default function AppShell({
  children,
  contentClassName,
}: AppShellProps) {
  return (
    <>
      <SidebarProvider>
        <SideBar />
        <SidebarInset>
          <Header />
          <div className={cn("flex-1 p-10", contentClassName)}>
            {children}
          </div>
        </SidebarInset>
      </SidebarProvider>
      <Toaster position="top-right" richColors />
    </>
  );
}

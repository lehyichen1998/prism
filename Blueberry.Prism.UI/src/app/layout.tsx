import { Navbar } from "@/components/Navbar";
import { SidebarInset, SidebarProvider, SidebarTrigger } from "@/components/ui/sidebar";
import { Toaster } from "@/components/ui/sonner";
import { UserMenu } from "@/components/UserMenu";
import { cn } from "@/lib/utils";
import { UserProvider } from "@auth0/nextjs-auth0/client";
import type { Metadata } from "next";
import localFont from "next/font/local";
import "./globals.css";

const aeonik = localFont({
	src: [
		{
			path: "../../public/Aeonik-Light.otf",
			style: "normal",
			weight: "100 300",
		},
		{
			path: "../../public/Aeonik-Regular.otf",
			style: "normal",
			weight: "400",
		},
		{
			path: "../../public/Aeonik-Medium.woff2",
			style: "normal",
			weight: "500",
		},
		{
			path: "../../public/Aeonik-Bold.otf",
			style: "normal",
			weight: "600 900",
		},
	],
	display: "auto",
	variable: "--font-sans",
});

export const metadata: Metadata = {
	title: "PRISM",
};

export default function RootLayout({
	children,
}: Readonly<{
	children: React.ReactNode;
}>) {
	return (
		<html lang="en">
			<UserProvider>
				<body
					className={cn(
						"min-h-screen bg-background font-sans antialiased",
						aeonik.variable
					)}
				>
					<SidebarProvider>
						<Navbar />
						<SidebarInset>
							<header className="flex h-16 shrink-0 items-center gap-2 border-b px-4">
								<SidebarTrigger className="-ml-1" />
								<div className="absolute inset-0 bg-muted/40 z-[-1]"></div>
								<div className="w-full flex-1"></div>
								<UserMenu />
							</header>
							<main className="flex flex-1 flex-col gap-4 p-4 lg:gap-6 lg:p-6">
								{children}
							</main>
							<Toaster richColors />
						</SidebarInset>
					</SidebarProvider>
				</body>
			</UserProvider>
		</html>
	);
}

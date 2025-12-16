"use client";

import {
	Sidebar,
	SidebarContent,
	SidebarGroup,
	SidebarGroupContent,
	SidebarGroupLabel,
	SidebarHeader,
	SidebarMenu,
	SidebarMenuButton,
	SidebarMenuItem,
	SidebarRail,
} from "@/components/ui/sidebar";
import { Permission } from "@/types/permission-types";
import Image from "next/image";
import Link from "next/link";
import { usePathname } from "next/navigation";

const sections: {
	title: string;
	items: {
		href: string;
		label: string;
		allowedPermissions?: Permission[];
	}[];
}[] = [
	{
		title: "Trading Platform Management",
		items: [
			{
				href: "/swaps",
				label: "Swaps",
				allowedPermissions: ["tradingSymbols:swaps:update"],
			},
			{
				href: "/holiday-setup",
				label: "Holiday Setup",
				allowedPermissions: ["tradingSymbols:holidaySetup:update"],
			},
			{
				href: "/sessions",
				label: "Sessions",
				allowedPermissions: ["tradingSymbols:sessions:update"],
			},
		],
	},
	{
		title: "LP Management",
		items: [
			{
				href: "/liquidities/dashboard",
				label: "Dashboard",
			},
			{
				href: "/liquidities/symbol-mappings",
				label: "Symbol Mappings",
			},
			{
				href: "/liquidities/symbol-multipliers",
				label: "Symbol Multipliers",
			},
		],
	},
	{
		title: "Analytics",
		items: [
			{
				href: "/reports",
				label: "Reports",
			},
		],
	},
	{
		title: "Admin Settings",
		items: [
			{
				href: "/servers",
				label: "Server Management",
			},
			{
				href: "/interest-rates",
				label: "Interest Rate Management",
			},
			{
				href: "/audit-logs",
				label: "Audit Logs",
			},
		],
	},
];

export const Navbar = () => {
	const pathname = usePathname();
	return (
		<Sidebar>
			<SidebarHeader className="h-16 justify-center">
				<Link href="/">
					<div className="flex gap-x-2">
						<div className="flex aspect-square size-8 items-center justify-center rounded-lg">
							<Image
								alt={"Blueberry Markets Logo"}
								src={"/logo_light_mode.png"}
								height={40}
								width={40}
							/>
						</div>
						<div className="flex flex-col gap-0.5 leading-none justify-center">
							<span className="font-semibold">PRISM</span>
						</div>
					</div>
				</Link>
			</SidebarHeader>
			<SidebarContent>
				{sections.map(({ title, items }) => (
					<SidebarGroup key={title}>
						<SidebarGroupLabel>{title}</SidebarGroupLabel>
						<SidebarGroupContent>
							<SidebarMenu>
								{items.map(({ label, href }) => (
									<SidebarMenuItem key={label}>
										<SidebarMenuButton asChild isActive={pathname === href}>
											<Link
												key={label}
												href={href}
												className="flex items-center gap-3 rounded-lg px-3 py-2 text-muted-foreground transition-all hover:text-primary hover:bg-primary/10 font-medium"
											>
												{label}
											</Link>
										</SidebarMenuButton>
									</SidebarMenuItem>
								))}
							</SidebarMenu>
						</SidebarGroupContent>
					</SidebarGroup>
				))}
			</SidebarContent>
			<SidebarRail />
		</Sidebar>
	);
};

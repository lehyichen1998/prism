import { Button } from "@/components/ui/button";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuLabel,
	DropdownMenuSeparator,
	DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { getSession, Session } from "@auth0/nextjs-auth0";
import { UserCircleIcon } from "@heroicons/react/20/solid";

export const UserMenu = async () => {
	const { user } = (await getSession()) as Session;

	return (
		<DropdownMenu>
			<DropdownMenuTrigger asChild>
				<Button variant="secondary" size="icon" className="rounded-full">
					<UserCircleIcon className="h-5 w-5 text-primary" />
				</Button>
			</DropdownMenuTrigger>
			<DropdownMenuContent align="end">
				<DropdownMenuLabel>{user?.name}</DropdownMenuLabel>
				<DropdownMenuSeparator />
				<a href={"/api/auth/logout"}>
					<DropdownMenuItem>Logout</DropdownMenuItem>
				</a>
			</DropdownMenuContent>
		</DropdownMenu>
	);
};

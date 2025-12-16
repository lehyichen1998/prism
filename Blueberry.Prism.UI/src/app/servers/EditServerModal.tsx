import { Button } from "@/components/ui/button";
import {
	Dialog,
	DialogContent,
	DialogHeader,
	DialogTitle,
	DialogTrigger,
} from "@/components/ui/dialog";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuLabel,
	DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { TradingServerResponse } from "@/types/trading-server-types";
import { EllipsisHorizontalIcon } from "@heroicons/react/24/outline";
import { useState } from "react";
import { EditTradingServerForm } from "./EditServerForm";

export const EditTradingServerActions = ({
	tradingServer,
}: {
	tradingServer: TradingServerResponse;
}) => {
	const [open, setOpen] = useState(false);

	return (
		<>
			<Dialog open={open} onOpenChange={setOpen}>
				<DropdownMenu>
					<DropdownMenuTrigger asChild>
						<Button variant="ghost" className="h-8 w-8 p-0">
							<EllipsisHorizontalIcon className="h-4 w-4" />
						</Button>
					</DropdownMenuTrigger>
					<DropdownMenuContent align="end">
						<DropdownMenuLabel>Actions</DropdownMenuLabel>
						<DialogTrigger asChild>
							<DropdownMenuItem onClick={() => setOpen(true)}>
								<span>Edit</span>
							</DropdownMenuItem>
						</DialogTrigger>
					</DropdownMenuContent>
				</DropdownMenu>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Edit Server</DialogTitle>
					</DialogHeader>
					<EditTradingServerForm
						tradingServer={tradingServer}
						onSubmit={() => setOpen(false)}
					/>
				</DialogContent>
			</Dialog>
		</>
	);
};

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
import { LiquiditySymbolMapping } from "@/types/liquidity-types";
import { EllipsisHorizontalIcon } from "@heroicons/react/24/outline";
import { EditLiquiditySymbolMappingForm } from "./EditLiquiditySymbolMappingForm";
import { useState } from "react";

export const EditLiquiditySymbolMappingActions = ({
	liquiditySymbolMapping,
}: {
	liquiditySymbolMapping: LiquiditySymbolMapping;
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
						<DialogTitle>Edit Symbol Mapping</DialogTitle>
					</DialogHeader>
					<EditLiquiditySymbolMappingForm
						liquidityMapping={liquiditySymbolMapping}
						onSubmit={() => setOpen(false)}
					/>
				</DialogContent>
			</Dialog>
		</>
	);
};

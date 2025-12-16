"use client";
import { Button } from "@/components/ui/button";
import {
	Dialog,
	DialogContent,
	DialogHeader,
	DialogTitle,
	DialogTrigger,
} from "@/components/ui/dialog";
import { PlusIcon } from "@heroicons/react/24/outline";
import { useState } from "react";
import { CreateLiquiditySymbolMappingForm } from "./CreateLiquiditySymbolMappingForm";

export const CreateSymbolMappingModal = () => {
	const [open, setOpen] = useState(false);

	return (
		<Dialog open={open} onOpenChange={setOpen}>
			<DialogTrigger asChild>
				<Button variant={"outline"}>
					<PlusIcon className="w-4 h-4 mr-2" />
					Add Symbol Mapping
				</Button>
			</DialogTrigger>
			<DialogContent>
				<DialogHeader>
					<DialogTitle>Add Symbol Mapping</DialogTitle>
				</DialogHeader>
				<CreateLiquiditySymbolMappingForm onSubmit={() => setOpen(false)} />
			</DialogContent>
		</Dialog>
	);
};

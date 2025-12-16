"use client";

import { cn } from "@/lib/utils";
import { ChevronUpDownIcon } from "@heroicons/react/20/solid";
import { Check } from "lucide-react";
import { useCallback, useEffect, useRef, useState } from "react";
import { Button } from "./ui/button";
import {
	Command,
	CommandEmpty,
	CommandGroup,
	CommandInput,
	CommandItem,
	CommandList,
} from "./ui/command";
import { Popover, PopoverContent, PopoverTrigger } from "./ui/popover";

interface SelectSearchProps {
	name: string;
	items: SelectSearchItem[] | undefined;
	defaultValue?: string | undefined;
	errorMessage?: string | null;
}

export interface SelectSearchItem {
	key: string;
	value: string | React.ReactNode;
}

export const SelectSearch = (props: SelectSearchProps) => {
	const triggerRef = useRef<HTMLButtonElement>(null);
	const { name, defaultValue, items, errorMessage } = props;
	const [open, setOpen] = useState(false);
	const [value, setValue] = useState("");
	
	useEffect(() => {
		if (defaultValue) {
			setValue(defaultValue);
		}
	}, [defaultValue]);
	const [contentWidth, setContentWidth] = useState<number | "auto">("auto");
	const [fieldError, setError] = useState<string | null>(errorMessage ?? null);

	const updateWidth = useCallback(() => {
		if (triggerRef.current) {
			setContentWidth(triggerRef.current.offsetWidth);
		}
	}, []);

	useEffect(() => {
		updateWidth();
		window.addEventListener("resize", updateWidth);
		return () => {
			window.removeEventListener("resize", updateWidth);
		};
	}, [updateWidth]);

	useEffect(() => {
		setError(errorMessage ?? null);
	}, [errorMessage]);

	return (
		<div className="mt-2">
			<Popover open={open} onOpenChange={setOpen}>
				<PopoverTrigger asChild>
					<Button
						variant="outline"
						role="combobox"
						aria-expanded={open}
						className={cn("flex w-full justify-between font-normal", {
							"border-destructive": !!fieldError,
						})}
						ref={triggerRef}
					>
						<span>{value || ""}</span>
						<ChevronUpDownIcon className="ml-2 h-4 w-4 shrink-0 opacity-50" />
					</Button>
				</PopoverTrigger>
				<PopoverContent
					className="p-0"
					style={{
						width: contentWidth,
					}}
				>
					<Command>
						<CommandInput />
						<CommandList>
							{items && items.length > 0 ? (
								<CommandGroup>
									{items.map((item) => (
										<CommandItem
											key={item.key}
											value={item.value?.toString() || ""}
											onSelect={(currentValue) => {
												setValue(currentValue === value ? "" : currentValue);
												setOpen(false);
												setError(null);
											}}
										>
											{item.value}
											<Check
												className={cn(
													"mr-2 h-4 w-4",
													value === item.value ? "opacity-100" : "opacity-0"
												)}
											/>
										</CommandItem>
									))}
								</CommandGroup>
							) : (
								<CommandEmpty>No results found.</CommandEmpty>
							)}
						</CommandList>
					</Command>
				</PopoverContent>
			</Popover>

			{fieldError && (
				<p className="text-destructive text-sm pt-1">{fieldError}</p>
			)}
			<input type="hidden" name={name} value={value || ""} />
		</div>
	);
};

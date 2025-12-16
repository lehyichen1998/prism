"use client";

import { X } from "lucide-react";
import * as React from "react";

import { Badge } from "@/components/ui/badge";
import {
	Command,
	CommandGroup,
	CommandItem,
	CommandList,
} from "@/components/ui/command";
import { cn } from "@/lib/utils";
import { Command as CommandPrimitive } from "cmdk";
import { useEffect, useState } from "react";

interface SelectMultipleProps {
	name: string;
	items: SelectMultipleItem[] | [];
	defaultValue?: SelectMultipleItem[] | undefined;
	errorMessage?: string | null;
}

export interface SelectMultipleItem {
	key: string;
	value: string;
}

export const SelectMultiple = (props: SelectMultipleProps) => {
	const { name, defaultValue, items, errorMessage } = props;
	const inputRef = React.useRef<HTMLInputElement>(null);
	const [open, setOpen] = React.useState(false);
	const [selected, setSelected] = React.useState<SelectMultipleItem[]>([]);
	const [inputValue, setInputValue] = React.useState("");
	const [fieldError, setError] = useState<string | null>(errorMessage ?? null);

	const handleUnselect = React.useCallback((item: SelectMultipleItem) => {
		setSelected((prev) => prev.filter((s) => s.value !== item.value));
	}, []);

	useEffect(() => {
		setError(errorMessage ?? null);
	}, [errorMessage]);

	useEffect(() => {
		if (defaultValue) {
			setSelected(defaultValue);
		}

	}, [defaultValue]);

	const handleKeyDown = React.useCallback(
		(e: React.KeyboardEvent<HTMLDivElement>) => {
			const input = inputRef.current;
			if (input) {
				if (e.key === "Delete" || e.key === "Backspace") {
					if (input.value === "") {
						setSelected((prev) => {
							const newSelected = [...prev];
							newSelected.pop();
							return newSelected;
						});
					}
				}

				if (e.key === "Escape") {
					input.blur();
				}
			}
		},
		[]
	);

	const selectables = items.filter((item) => !selected.some(s => s.key === item.key));
	return (
		<div className="mt-2">
			<Command onKeyDown={handleKeyDown} className="overflow-visible">
				<div
					className={cn(
						"group rounded-md border border-input px-3 py-2 text-sm focus-within:ring-1 focus-within:ring-ring",
						{
							"border-destructive": !!fieldError,
						}
					)}
				>
					<div className="flex flex-wrap gap-1">
						{selected.map((framework) => {
							return (
								<Badge key={framework.key} variant="secondary">
									{framework.value}
									<button
										className="ml-1 rounded-full outline-none ring-offset-background focus:ring-1 focus:ring-ring focus:ring-offset-2"
										onKeyDown={(e) => {
											if (e.key === "Enter") {
												handleUnselect(framework);
											}
										}}
										onMouseDown={(e) => {
											e.preventDefault();
											e.stopPropagation();
										}}
										onClick={() => handleUnselect(framework)}
									>
										<X className="h-3 w-3 text-muted-foreground hover:text-foreground" />
									</button>
								</Badge>
							);
						})}
						<CommandPrimitive.Input
							ref={inputRef}
							value={inputValue}
							onValueChange={setInputValue}
							onBlur={(e) => {
								setOpen(false);
							}}
							onFocus={() => setOpen(true)}
							className="ml-2 flex-1 outline-none placeholder:text-muted-foreground"
						/>
					</div>
				</div>
				<div className="relative">
					<CommandList>
						{open && selectables.length > 0 ? (
							<div
								data-command-list
								className="mt-2 absolute bg-white top-0 w-full rounded-md border shadow-md animate-in z-10 max-h-[300px] overflow-y-auto overflow-x-hidden"
								onMouseDown={(e) => {
									e.preventDefault();
									e.stopPropagation();
								}}
							>
								<CommandGroup>
									{selectables.map((item) => {
										return (
											<CommandItem
												key={item.key}
												onMouseDown={(e) => {
													e.preventDefault();
													e.stopPropagation();
												}}
												onSelect={(value) => {
													setError(null);
													setInputValue("");
													setSelected((prev) => [...prev, item]);
												}}
												className={"cursor-pointer"}
											>
												{item.value}
											</CommandItem>
										);
									})}
								</CommandGroup>
							</div>
						) : null}
					</CommandList>
				</div>
			</Command>

			{fieldError && <p className="text-destructive text-sm">{fieldError}</p>}
			<input
				type="hidden"
				name={name}
				value={selected.map((item) => item.key).join(",") || ""}
			/>
		</div>
	);
};

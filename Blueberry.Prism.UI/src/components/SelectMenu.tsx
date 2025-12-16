"use client";

import {
	Select,
	SelectContent,
	SelectGroup,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from "@/components/ui/select";
import { cn } from "@/lib/utils";
import { useEffect, useState } from "react";

interface SelectProps {
	name: string;
	items: SelectMenuItem[];
	defaultValue?: string | undefined;
	errorMessage?: string | null;
	onChange?: (value: string) => void;
}

export interface SelectMenuItem {
	key: string;
	value: string | React.ReactNode;
}

export const SelectMenu = (props: SelectProps) => {
	const { name, items, defaultValue, errorMessage, onChange } = props;
	const [fieldError, setError] = useState<string | null>(errorMessage ?? null);

	useEffect(() => {
		setError(errorMessage ?? null);
	}, [errorMessage]);

	return (
		<div className="mt-2">
			<Select
				name={name}
				defaultValue={defaultValue}
				onValueChange={(value) => {
					setError(null);
					onChange?.(value);
				}}
			>
				<SelectTrigger className={cn({ "border-destructive": !!fieldError })}>
					<SelectValue />
				</SelectTrigger>
				<SelectContent>
					<SelectGroup>
						{items.map((item) => (
							<SelectItem value={item.key} key={item.key}>
								{item.value}
							</SelectItem>
						))}
					</SelectGroup>
				</SelectContent>
			</Select>
			{fieldError && (
				<p className="text-destructive text-sm pt-1">{fieldError}</p>
			)}
		</div>
	);
};

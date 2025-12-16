"use client";

import { useEffect, useState } from "react";
import { Input } from "./ui/input";
import { cn } from "@/lib/utils";

export interface SimpleInputProps extends React.ComponentProps<"input"> {
	errorMessage?: string | null;
}

export const SimpleInput = ({ errorMessage, ...props }: SimpleInputProps) => {
	const [fieldError, setError] = useState<string | null>(errorMessage ?? null);

	useEffect(() => {
		setError(errorMessage ?? null);
	}, [errorMessage]);

	return (
		<>
			<Input
				{...props}
				className={cn({ "border-destructive": !!fieldError })}
				onChange={() => {
					setError(null);
				}}
			/>
			{fieldError && (
				<p className="text-destructive text-sm pt-1">{fieldError}</p>
			)}
		</>
	);
};

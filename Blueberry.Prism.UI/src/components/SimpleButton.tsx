"use client";

import { Button, ButtonProps } from "@/components/ui/button";
import { ArrowPathIcon } from "@heroicons/react/24/outline";

export interface SimpleButtonProps extends ButtonProps {
	children: React.ReactNode;
	isLoading?: boolean;
}

export const SimpleButton = ({
	children,
	isLoading = false,
	...props
}: SimpleButtonProps) => {
	return (
		<Button disabled={isLoading} {...props}>
			{isLoading && <ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />}
			{children}
		</Button>
	);
};

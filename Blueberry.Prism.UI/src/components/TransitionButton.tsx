"use client";

import { useTransition } from "react";
import { SimpleButton } from "./SimpleButton";

export const TransitionButton = ({
	children,
	onClick,
}: {
	children: React.ReactNode;
	onClick: () => void;
}) => {
	const [pending, startTransition] = useTransition();

	const handleClick = async () => {
		startTransition(() => {
			onClick();
		});
	};

	return (
		<SimpleButton type="submit" isLoading={pending} onClick={handleClick}>
			{children}
		</SimpleButton>
	);
};

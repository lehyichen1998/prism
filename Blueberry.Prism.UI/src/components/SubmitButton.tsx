"use client";

import { useFormStatus } from "react-dom";
import { SimpleButton } from "./SimpleButton";

export const SubmitButton = ({ children }: { children: React.ReactNode }) => {
	const status = useFormStatus();

	return (
		<SimpleButton type="submit" isLoading={status.pending}>
			{children}
		</SimpleButton>
	);
};

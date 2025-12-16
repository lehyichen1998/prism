"use client";

import {
	SwapFormData,
	SwapUpdateFormStatus,
	updateSwaps,
} from "@/actions/trading-symbol-actions";
import { Button } from "@/components/ui/button";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { ArrowPathIcon } from "@heroicons/react/24/outline";
import { useEffect, useState } from "react";
import { useFormState } from "react-dom";

export const SwapUpdateStatus = ({
	formData,
}: {
	formData: SwapFormData[];
}) => {
	const [formStatus, buildSwapsAction] = useFormState<
		SwapUpdateFormStatus,
		SwapFormData
	>(updateSwaps, {} as SwapUpdateFormStatus);
	const [updates, setUpdates] = useState<SwapUpdateFormStatus[]>([]);

	const updateSymbolState = (
		symbol: string,
		platform: string,
		newStatus: SwapUpdateFormStatus
	) => {
		setUpdates((prev) =>
			prev.map((current) =>
				current.tradingSymbol === symbol && current.tradingPlatform === platform
					? newStatus
					: current
			)
		);
	};

	useEffect(() => {
		if (formStatus?.tradingSymbol) {
			updateSymbolState(
				formStatus.tradingSymbol,
				formStatus.tradingPlatform,
				formStatus
			);
		}
	}, [formStatus]);

	useEffect(() => {
		if (updates.length > 0) {
			return;
		}

		setUpdates(
			formData.map((data) => ({
				tradingSymbol: data.tradingSymbol,
				tradingPlatform: data.tradingPlatform,
				status: "pending",
			}))
		);
	}, []);

	useEffect(() => {
		const pendingForm = formData.find((form) => {
			const formState = updates.find(
				(item) =>
					item.tradingSymbol === form.tradingSymbol &&
					item.tradingPlatform === form.tradingPlatform
			);
			return formState?.status === "pending";
		});

		if (!pendingForm || updates.some((item) => item.status === "submitting")) {
			return;
		}

		const formState = updates.find(
			(item) =>
				item.tradingSymbol === pendingForm.tradingSymbol &&
				item.tradingPlatform === pendingForm.tradingPlatform
		);

		if (!formState) {
			return;
		}

		formState.status = "submitting";
		updateSymbolState(
			pendingForm.tradingSymbol,
			pendingForm.tradingPlatform,
			formState
		);
		buildSwapsAction(pendingForm);
	}, [updates]);

	return (
		<>
			<div className="space-y-4">
				<div className="space-y-1">
					<h2 className="text-xl font-semibold">Update Status</h2>
					<p className="text-sm text-muted-foreground">
						Tracking status of swap updates
					</p>
				</div>
				<Table>
					<TableHeader>
						<TableRow>
							<TableHead>Symbol</TableHead>
							<TableHead>Platform</TableHead>
							<TableHead>Status</TableHead>
							<TableHead>Details</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{updates.map((update, index) => (
							<TableRow key={index}>
								<TableCell>{update.tradingSymbol}</TableCell>
								<TableCell>{update.tradingPlatform}</TableCell>
								<TableCell>
									{update.status !== "submitting" && (
										<div
											className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
												update.status === "success"
													? "bg-green-100 text-green-800"
													: update.status === "pending"
													? "bg-yellow-100 text-yellow-800"
													: "bg-red-100 text-red-800"
											}`}
										>
											{update.status.charAt(0).toUpperCase() +
												update.status.slice(1)}
										</div>
									)}
									{update.status === "submitting" && (
										<ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />
									)}
								</TableCell>
								<TableCell className="text-sm text-muted-foreground">
									{update.error || "-"}
								</TableCell>
							</TableRow>
						))}
					</TableBody>
				</Table>
			</div>
			{updates.length > 0 &&
				updates.every(
					(item) => item.status != "pending" && item.status != "submitting"
				) && (
					<div className="flex gap-4 justify-end mt-4">
						<Button variant="outline" onClick={() => window.location.reload()}>
							Update another swap
						</Button>
					</div>
				)}
		</>
	);
};

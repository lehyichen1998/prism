"use client";

import {
	createHoliday,
	HolidaySetupFormData,
	HolidaySetupFormStatus,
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

export const HolidaySetupStatus = ({
	formData,
}: {
	formData: HolidaySetupFormData[];
}) => {
	const [formStatus, buildHolidayAction] = useFormState<
		HolidaySetupFormStatus,
		HolidaySetupFormData
	>(createHoliday, {} as HolidaySetupFormStatus);
	const [updates, setUpdates] = useState<HolidaySetupFormStatus[]>([]);

	const updateSymbolState = (
		server: string,
		symbol: string | undefined,
		security: string | undefined,
		newStatus: HolidaySetupFormStatus
	) => {
		setUpdates((prev) =>
			prev.map((current) =>
				current.tradingSymbol === symbol &&
				current.security === security &&
				current.tradingServer === server
					? newStatus
					: current
			)
		);
	};

	useEffect(() => {
		if (formStatus?.tradingSymbol || formStatus?.security) {
			updateSymbolState(
				formStatus.tradingServer,
				formStatus.tradingSymbol,
				formStatus.security,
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
				security: data.security,
				tradingPlatform: data.tradingPlatform,
				tradingServer: data.tradingServer,
				status: "pending",
			}))
		);
	}, []);

	useEffect(() => {
		const pendingForm = formData.find((form) => {
			const formState = updates.find(
				(item) =>
					item.tradingSymbol === form.tradingSymbol &&
					item.security === form.security &&
					item.tradingServer === form.tradingServer
			);
			return formState?.status === "pending";
		});

		if (!pendingForm || updates.some((item) => item.status === "submitting")) {
			return;
		}

		const formState = updates.find(
			(item) =>
				item.tradingSymbol === pendingForm.tradingSymbol &&
				item.security === pendingForm.security &&
				item.tradingServer === pendingForm.tradingServer
		);

		if (!formState) {
			return;
		}

		formState.status = "submitting";
		updateSymbolState(
			pendingForm.tradingServer,
			pendingForm.tradingSymbol,
			pendingForm.security,
			formState
		);
		buildHolidayAction(pendingForm);
	}, [updates]);

	return (
		<>
			<div className="space-y-4">
				<div className="space-y-1">
					<h2 className="text-xl font-semibold">Create Holiday Status</h2>
					<p className="text-sm text-muted-foreground">
						Tracking status of holiday creation
					</p>
				</div>
				<Table>
					<TableHeader>
						<TableRow>
							<TableHead>Symbol</TableHead>
							<TableHead>Security</TableHead>
							<TableHead>Platform</TableHead>
							<TableHead>Server</TableHead>
							<TableHead>Status</TableHead>
							<TableHead>Details</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{updates.map((update, index) => (
							<TableRow key={index}>
								<TableCell>{update.tradingSymbol ?? "-"}</TableCell>
								<TableCell>{update.security ?? "-"}</TableCell>
								<TableCell>{update.tradingPlatform}</TableCell>
								<TableCell>{update.tradingServer}</TableCell>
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
							Create another holiday
						</Button>
					</div>
				)}
		</>
	);
};

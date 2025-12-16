"use client";

import { HolidaySetupFormData } from "@/actions/trading-symbol-actions";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { ArrowPathIcon } from "@heroicons/react/24/outline";

export const HolidaySetupReview = ({
	reviewData,
	isLoading = false,
}: {
	reviewData: HolidaySetupFormData[];
	isLoading?: boolean;
}) => {
	return (
		<>
			<div className="space-y-1">
				<h2 className="text-xl font-semibold">Review Your Submission</h2>
				<p className="text-sm text-muted-foreground">
					Please review the details below before submitting
				</p>
			</div>
			{!isLoading && (
				<Table>
					<TableHeader>
						<TableRow>
							<TableHead>Symbol</TableHead>
							<TableHead>Security</TableHead>
							<TableHead>Platform</TableHead>
							<TableHead>Server</TableHead>
							<TableHead>Date</TableHead>
							<TableHead>Start Time</TableHead>
							<TableHead>End Time</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{reviewData.map((data, index) => (
							<TableRow key={index}>
								<TableCell>{data?.tradingSymbol ?? "-"}</TableCell>
								<TableCell>{data?.security ?? "-"}</TableCell>
								<TableCell>{data?.tradingPlatform ?? "-"}</TableCell>
								<TableCell>{data?.tradingServer ?? "-"}</TableCell>
								<TableCell>
									{data?.date
										? new Date(data.date).toLocaleDateString("en-US")
										: "-"}
								</TableCell>
								<TableCell>{data?.startTime ?? "-"}</TableCell>
								<TableCell>{data?.endTime ?? "-"}</TableCell>
							</TableRow>
						))}
					</TableBody>
				</Table>
			)}
			{isLoading && (
				<div className="flex justify-center">
					<ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />
				</div>
			)}
		</>
	);
};

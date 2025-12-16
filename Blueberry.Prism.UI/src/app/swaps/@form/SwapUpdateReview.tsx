"use client";

import { SwapFormData } from "@/actions/trading-symbol-actions";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { ArrowPathIcon } from "@heroicons/react/24/outline";

export const SwapUpdateReview = ({
	reviewData,
	isLoading = false,
}: {
	reviewData: SwapFormData[];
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
							<TableHead>Platform</TableHead>
							<TableHead>Type</TableHead>
							<TableHead>Short Rate</TableHead>
							<TableHead>Long Rate</TableHead>
							<TableHead>Date</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{reviewData.map((data, index) => (
							<TableRow key={index}>
								<TableCell>{data?.tradingSymbol ?? "-"}</TableCell>
								<TableCell>{data?.tradingPlatform ?? "-"}</TableCell>
								<TableCell>{data?.swapType ?? "-"}</TableCell>
								<TableCell>
									{data?.askRate ? Number(data.askRate).toFixed(5) : "-"}
								</TableCell>
								<TableCell>
									{data?.bidRate ? Number(data.bidRate).toFixed(5) : "-"}
								</TableCell>
								<TableCell>
									{data?.date
										? new Date(data.date).toLocaleDateString("en-US")
										: "-"}
								</TableCell>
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

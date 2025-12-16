"use client";

import { SessionFormData } from "@/actions/trading-symbol-actions";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { ArrowPathIcon } from "@heroicons/react/24/outline";

const days = [
	"Sunday",
	"Monday",
	"Tuesday",
	"Wednesday",
	"Thursday",
	"Friday",
	"Saturday",
];

function formatTimeString(hours: number, minutes: number): string {
	const paddedHours = hours.toString().padStart(2, "0");
	const paddedMinutes = minutes.toString().padStart(2, "0");
	return `${paddedHours}:${paddedMinutes}`;
}

export const SessionsReview = ({
	reviewData,
	isLoading = false,
}: {
	reviewData: SessionFormData[];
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
				<>
					<Table>
						<TableHeader>
							<TableRow>
								<TableHead>Symbol</TableHead>
								<TableHead>Platform</TableHead>
								<TableHead>Day</TableHead>
								<TableHead className="text-end">Market Open</TableHead>
								<TableHead className="text-end">Market Close</TableHead>
								<TableHead className="text-end">Trading Open</TableHead>
								<TableHead className="text-end">Trading Close</TableHead>
							</TableRow>
						</TableHeader>

						<TableBody>
							{reviewData.map((data, index) => {
								return data.quoteSessions.map((sessions, qIndex) =>
									sessions.sessions.map((session, sIndex) => (
										<TableRow key={index}>
											<TableCell>
												{sIndex == 0 && qIndex == 0 ? data.tradingSymbol : ""}
											</TableCell>
											<TableCell>
												{sIndex == 0 && qIndex == 0 ? data.tradingPlatform : ""}
											</TableCell>
											<TableCell>
												{sIndex == 0 ? days[sessions.dayofWeek] : ""}
											</TableCell>
											<TableCell className="text-end">
												{formatTimeString(session.openHour, session.openMin)}
											</TableCell>
											<TableCell className="text-end">
												{formatTimeString(session.closeHour, session.closeMin)}
											</TableCell>
											<TableCell className="text-end">
												{formatTimeString(
													data.tradeSessions[qIndex]?.sessions[sIndex]
														?.openHour,
													data.tradeSessions[qIndex]?.sessions[sIndex]?.openMin
												)}
											</TableCell>
											<TableCell className="text-end">
												{formatTimeString(
													data.tradeSessions[qIndex]?.sessions[sIndex]
														?.closeHour,
													data.tradeSessions[qIndex]?.sessions[sIndex]?.closeMin
												)}
											</TableCell>
										</TableRow>
									))
								);
							})}
						</TableBody>
					</Table>
				</>
			)}
			{isLoading && (
				<div className="flex justify-center">
					<ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />
				</div>
			)}
		</>
	);
};

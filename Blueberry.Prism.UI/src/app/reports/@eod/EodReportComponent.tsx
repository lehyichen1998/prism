"use client";

import {
	downloadReport,
	EodReportStatus,
	generateEodReport,
} from "@/actions/report-actions";
import DateRangePicker from "@/components/DateRangePicker";
import { SimpleButton } from "@/components/SimpleButton";
import { Progress } from "@/components/ui/progress";
import { formatDateToString } from "@/lib/utils";
import { useEffect, useState, useTransition } from "react";
import { DateRange } from "react-day-picker";

export const EodReportComponent = () => {
	const [currentFile, setCurrentFile] = useState<string | null>(null);
	const [error, setError] = useState<string | null>(null);
	const [range, setRange] = useState<DateRange | undefined>(undefined);
	const [updates, setUpdates] = useState<EodReportStatus[]>([
		{
			reportKey: "Charges",
			status: null,
		},
		{
			reportKey: "Isam",
			status: null,
		},
		{
			reportKey: "OneZero26D",
			status: null,
		},
		{
			reportKey: "ScopeMarkets",
			status: null,
		},
		{
			reportKey: "Lmax",
			status: null,
		},
		{
			reportKey: "FinaltoAu",
			status: null,
		},
	]);
	const [isDownloading, startTransition] = useTransition();

	const updateStatus = (
		reportKey: string,
		status: "pending" | "retrieving" | "success" | "error"
	) => {
		setUpdates((prev) =>
			prev.map((current) =>
				current.reportKey === reportKey ? { ...current, status } : current
			)
		);
	};

	useEffect(() => {
		const pendingReport = updates.find((item) => item.status === "pending");

		if (
			!pendingReport ||
			updates.some((item) => item.status === "retrieving")
		) {
			return;
		}

		updateStatus(pendingReport.reportKey, "retrieving");

		const fetchEodReport = async () => {
			const response = await generateEodReport(
				pendingReport.reportKey,
				formatDateToString(range?.from ?? new Date()),
				formatDateToString(range?.to ?? new Date()),
				currentFile
			);
			if (response.status === "success") {
				updateStatus(pendingReport.reportKey, "success");
				setCurrentFile(response.data as string);
			} else {
				updateStatus(pendingReport.reportKey, "error");
				setError(response.error || "An unknown error occurred");
			}
		};

		fetchEodReport();
	}, [updates]);

	const handleGenerate = async () => {
		setError(null);
		setUpdates((prev) =>
			prev.map((item) => ({
				...item,
				status: "pending",
			}))
		);
	};

	const handleDownload = async () => {
		if (!currentFile) {
			return;
		}

		startTransition(async () => {
			try {
				const { data, filename, contentType, error } = await downloadReport(
					currentFile
				);

				if (!data || !filename || !contentType) {
					setError(error || "Error downloading report.");
					return;
				}

				const binaryString = window.atob(data);
				const bytes = new Uint8Array(binaryString.length);
				for (let i = 0; i < binaryString.length; i++) {
					bytes[i] = binaryString.charCodeAt(i);
				}
				const blob = new Blob([bytes], { type: contentType });
				const url = URL.createObjectURL(blob);
				const link = document.createElement("a");
				link.href = url;
				link.download = filename;
				document.body.appendChild(link);
				link.click();

				document.body.removeChild(link);
				URL.revokeObjectURL(url);
			} catch (error) {
				setError(
					error instanceof Error ? error.message : "Error downloading report."
				);
			}
		});

		setTimeout(() => {
			setCurrentFile(null);
		}, 1000);
	};

	const handleRangeSelected = (range: DateRange) => {
		setRange(range);
	};

	const isReportGenerating =
		updates.some(
			(item) => item.status === "pending" || item.status === "retrieving"
		) && !error;

	const completedPercentage =
		(updates.reduce((acc, item) => {
			if (item.status === "success") {
				return acc + 1;
			} else if (item.status === "retrieving") {
				return acc + 0.5;
			}
			return acc;
		}, 0) /
			updates.length) *
		100;

	return (
		<div className="flex flex-col gap-4">
			<DateRangePicker
				defaultRange={range}
				onRangeSelected={handleRangeSelected}
			/>
			{isReportGenerating && (
				<div className="flex flex-col items-end">
					<Progress value={completedPercentage} />
					<p className="text-muted-foreground">
						{Math.round(completedPercentage)}%
					</p>
				</div>
			)}
			{error && <p className="text-red-500">{error}</p>}
			{(!currentFile || isReportGenerating) && (
				<div className="w-fit">
					<SimpleButton onClick={handleGenerate} isLoading={isReportGenerating}>
						Generate
					</SimpleButton>
				</div>
			)}
			{!isReportGenerating && currentFile && (
				<>
					<p className="text-green-500">Report generated successfully.</p>
					<div className="w-fit">
						<SimpleButton onClick={handleDownload} isLoading={isDownloading}>
							Download
						</SimpleButton>
					</div>
				</>
			)}
		</div>
	);
};

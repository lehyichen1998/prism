"use client";

import { getABookRecords } from "@/actions/liquidity-actions";
import { Badge } from "@/components/ui/badge";
import { Skeleton } from "@/components/ui/skeleton";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { LIQUIDITY_PROVIDERS } from "@/lib/constants";
import { ABookRecords } from "@/types/liquidity-types";
import { ArrowPathIcon } from "@heroicons/react/24/outline";
import { useEffect, useState } from "react";

export const ABookMonitorTable = () => {
	const [data, setData] = useState<ABookRecords>({});
	const [updates, setUpdates] = useState<
		{
			provider: string;
			status: "pending" | "submitting" | "success";
		}[]
	>(
		[...Object.keys(LIQUIDITY_PROVIDERS), "Blueberry"].map((provider) => ({
			provider,
			status: "pending",
		}))
	);

	const symbols = Array.from(
		new Set(
			Object.values(data)
				.flat()
				.filter(
					(item): item is { symbol: string; netPosition: number } =>
						item !== null && item !== undefined
				)
				.map((item) => item.symbol)
		)
	);

	const hasNonZeroPosition = (symbol: string, data: ABookRecords): boolean => {
		return [...Object.keys(LIQUIDITY_PROVIDERS), "Blueberry"].some(
			(provider) => {
				const position =
					data[provider]?.find((item) => item.symbol === symbol)?.netPosition ??
					0;
				return position !== 0;
			}
		);
	};

	useEffect(() => {
		const fetchABookRecords = async (provider: string) => {
			const response = await getABookRecords(provider);
			if (response.success) {
				let responseData = response.data as ABookRecords;
				responseData = {
					...data,
					[provider]: responseData[provider],
				};

				setData(responseData);
				setUpdates((prev) =>
					prev.map((update) =>
						update.provider === provider
							? { ...update, status: "success" }
							: update
					)
				);
			}
		};

		const { Blueberry, ...rest } = data;
		if (updates.every((update) => update.status === "success")) {
			const totalLpPositions = symbols.map((symbol) => {
				const netPosition = Object.entries(data)
					.filter(([provider]) =>
						[...Object.keys(LIQUIDITY_PROVIDERS)].includes(provider)
					)
					.reduce((sum, [_, records]) => {
						return (
							sum + (records.find((r) => r.symbol === symbol)?.netPosition ?? 0)
						);
					}, 0);

				return {
					symbol,
					netPosition,
				};
			});
			setData({
				...rest,
				"Total LP": totalLpPositions,
				Blueberry,
			});
		}

		const provider = updates.find(
			(item) => item.status === "pending"
		)?.provider;

		if (!provider) {
			return;
		}

		if (
			updates.find((update) => update.provider === provider)?.status !==
				"pending" ||
			updates.some((update) => update.status === "submitting")
		) {
			return;
		}

		setUpdates((prev) =>
			prev.map((update) =>
				update.provider === provider
					? { ...update, status: "submitting" }
					: update
			)
		);

		fetchABookRecords(provider);
	}, [updates]);

	return data && Object.keys(data).length > 0 ? (
		<div className="flex justify-center">
			<div className="w-full border border-slate-100 rounded-sm">
				<Table className="w-full">
					<TableHeader className="border-b-2">
						<TableRow>
							<TableHead className="w-[20%] py-2 font-bold text-md bg-white text-slate-900 bg-slate-100">
								Symbol
							</TableHead>
							{[
								...Object.keys(LIQUIDITY_PROVIDERS),
								"Total LP",
								"Blueberry",
							].map((key, index) => {
								return (
									<TableHead
										className={
											"w-[13%] text-right py-2 font-bold text-md text-slate-900 bg-slate-100"
										}
										key={key}
									>
										{LIQUIDITY_PROVIDERS[key] || key}
									</TableHead>
								);
							})}
							<TableHead className="w-[15%] text-center py-2 font-bold text-md text-slate-900 bg-slate-100">
								Status
							</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{symbols
							.filter((symbol) => hasNonZeroPosition(symbol, data))
							.map((symbol) => (
								<TableRow key={symbol} className="hover:bg-slate-100 group">
									<TableCell className="py-3 font-medium group-hover:bg-slate-100">
										{symbol}
									</TableCell>
									{[
										...Object.keys(LIQUIDITY_PROVIDERS),
										"Total LP",
										"Blueberry",
									].map((key, index) => {
										const netPosition =
											data[key]?.find((item) => item.symbol === symbol)
												?.netPosition ?? 0;
										return (
											<TableCell
												key={key}
												className={`text-right py-3 group-hover:bg-slate-100 ${
													index % 2 === 0 ? "bg-slate-50" : "bg-white"
												}`}
											>
												{(key === "Total LP" &&
													updates.every(
														(update) => update.status === "success"
													)) ||
												updates.find((update) => update.provider === key)
													?.status === "success" ? (
													<span
														className={`${
															netPosition > 0
																? "text-green-600"
																: netPosition < 0
																? "text-red-600"
																: ""
														}`}
													>
														{netPosition.toLocaleString(undefined, {
															minimumFractionDigits: 2,
															maximumFractionDigits: 2,
														})}
													</span>
												) : (
													<div className="flex items-center justify-end">
														<ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />
													</div>
												)}
											</TableCell>
										);
									})}
									<TableCell className="text-center py-3 group-hover:bg-slate-100">
										{(() => {
											const totalLpPosition =
												data["Total LP"]?.find((item) => item.symbol === symbol)
													?.netPosition ?? 0;
											const blueberryPosition =
												data["Blueberry"]?.find(
													(item) => item.symbol === symbol
												)?.netPosition ?? 0;
											const isMatched =
												Math.abs(totalLpPosition - blueberryPosition) < 0.01;

											return totalLpPosition === 0 &&
												blueberryPosition !== 0 ? (
												<>
													<span>-</span>
												</>
											) : isMatched ? (
												<Badge className="bg-green-500 hover:bg-green-600">
													Match 💕
												</Badge>
											) : (
												<Badge
													variant="destructive"
													className="bg-rose-300 hover:bg-rose-600"
												>
													Break 💔
												</Badge>
											);
										})()}
									</TableCell>
								</TableRow>
							))}
					</TableBody>
				</Table>
			</div>
		</div>
	) : (
		<>
			<Skeleton className="flex h-[80vh]" />
		</>
	);
};

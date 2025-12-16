"use client";

import { getMetrics } from "@/actions/liquidity-actions";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { LIQUIDITY_PROVIDERS } from "@/lib/constants";
import { LiquidityMetrics } from "@/types/liquidity-types";
import { useEffect, useState } from "react";
import { MetricsTableCell } from "./MetricsTableCell";

export const MetricsTable = () => {
	const [data, setData] = useState<LiquidityMetrics>({});
	const [updates, setUpdates] = useState<
		{
			provider: string;
			status: "pending" | "submitting" | "success";
		}[]
	>(
		[...Object.keys(LIQUIDITY_PROVIDERS)].map((provider) => ({
			provider,
			status: "pending",
		}))
	);

	useEffect(() => {
		const fetchMetrics = async (provider: string) => {
			const response = await getMetrics(provider);
			if (response.success) {
				let responseData = response.data as LiquidityMetrics;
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

		fetchMetrics(provider);
	}, [updates]);

	return (
		<div className="flex justify-center">
			<div className="w-full border border-slate-100 rounded-sm">
				<Table className="w-full">
					<TableHeader className="border-b-2 text-md bg-white bg-slate-100">
						<TableRow>
							<TableHead className="w-[12%] font-bold text-slate-900 py-2">
								Liquidity Provider
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								Balance
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								Net Exposure
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								NOP Limit
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								NOP Utilization
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								Margin
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								Margin Utilization
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								PnL
							</TableHead>
							<TableHead className="w-[11%] font-bold text-slate-900 py-2 text-right">
								Free Money/Margin
							</TableHead>
						</TableRow>
					</TableHeader>
					<TableBody>
						{Object.keys(LIQUIDITY_PROVIDERS).map((provider) => {
							const metric = data[provider];
							const isLoading =
								updates.find((update) => update.provider === provider)
									?.status !== "success";
							return (
								<TableRow key={provider} className="hover:bg-slate-100 group">
									<TableCell className="py-3 font-medium group-hover:bg-slate-100">
										{provider}
									</TableCell>
									<MetricsTableCell
										value={metric?.balance}
										index={1}
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.netExposure}
										index={2}
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.nopLimit}
										index={3}
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.nopUtilization}
										index={4}
										isPercentage
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.margin}
										index={5}
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.marginUtilization}
										index={6}
										isPercentage
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.pnl}
										index={7}
										isLoading={isLoading}
									/>
									<MetricsTableCell
										value={metric?.freeMoney}
										index={8}
										isLoading={isLoading}
									/>
								</TableRow>
							);
						})}
					</TableBody>
				</Table>
			</div>
		</div>
	);
};

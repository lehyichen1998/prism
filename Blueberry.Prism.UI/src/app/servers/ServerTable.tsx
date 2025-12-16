"use client";

import { Badge } from "@/components/ui/badge";
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from "@/components/ui/table";
import { TradingServerResponse } from "@/types/trading-server-types";
import { EditTradingServerActions } from "./EditServerModal";

export const ServerTable = ({
	servers,
	canUpdate,
}: {
	servers: TradingServerResponse[];
	canUpdate: boolean;
}) => {
	return (
		<>
			<Table>
				<TableHeader>
					<TableRow>
						<TableHead className="w-1/6">Name</TableHead>
						<TableHead className="w-1/6">Platform</TableHead>
						<TableHead className="w-1/6">Free Memory Threshold</TableHead>
						<TableHead className="w-1/6 text-center">Alerts</TableHead>
						<TableHead className="w-1/6 text-center">Status</TableHead>
						<TableHead className="w-1/6"></TableHead>
					</TableRow>
				</TableHeader>
				<TableBody>
					{servers.map((data, index) => (
						<TableRow key={index}>
							<TableCell>{data.name.replace("Prism_", "") ?? "-"}</TableCell>
							<TableCell>{data.platform ?? "-"}</TableCell>
							<TableCell>{data.freeMemoryThreshold ?? "-"}</TableCell>
							<TableCell className="text-center">
								<Badge variant={data.alertsEnabled ? "enabled" : "secondary"}>
									{data.alertsEnabled ? "Enabled" : "Disabled"}
								</Badge>
							</TableCell>
							<TableCell className="text-center">
								<Badge variant={data.isActive ? "default" : "secondary"}>
									{data.isActive ? "Active" : "Inactive"}
								</Badge>
							</TableCell>
							<TableCell className="text-center">
								{canUpdate && <EditTradingServerActions tradingServer={data} />}
							</TableCell>
						</TableRow>
					))}
				</TableBody>
			</Table>
		</>
	);
};

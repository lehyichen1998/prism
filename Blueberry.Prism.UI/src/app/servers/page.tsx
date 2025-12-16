import { getTradingServers } from "@/actions/trading-server-actions";
import { parseJwt } from "@/lib/utils";
import { TradingServerResponse } from "@/types/trading-server-types";
import { getSession, Session } from "@auth0/nextjs-auth0";
import { ServerTable } from "./ServerTable";
import { Permission } from "@/types/permission-types";

const fetchTradingServers = async (): Promise<TradingServerResponse[]> => {
	"use server";

	const response = await getTradingServers();

	return response.data as TradingServerResponse[];
};

export default async function Servers() {
	const servers = await fetchTradingServers();
	const { accessToken } = (await getSession()) as Session;

	const payload = parseJwt<{ permissions: string[] }>(accessToken!);

	return (
		<ServerTable
			servers={servers}
			canUpdate={payload.permissions?.some((p: Permission) =>
				["tradingServers:update"].includes(p)
			)}
		/>
	);
}

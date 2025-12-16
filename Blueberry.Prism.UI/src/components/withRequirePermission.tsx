import { parseJwt } from "@/lib/utils";
import { Permission } from "@/types/permission-types";
import { getSession, Session } from "@auth0/nextjs-auth0";
import { ComponentType } from "react";

export const withRequirePermission =
	<P extends object>(
		Component: ComponentType<P>,
		permissions: Permission[],
		passThrough: boolean = false
	) =>
	async (props: P) => {
		const { accessToken } = (await getSession()) as Session;

		const payload = parseJwt<{ permissions: string[] }>(accessToken!);
		if (
			!payload.permissions?.some((up: Permission) => permissions.includes(up))
		) {
			return null;
		}

		return (
			<Component
				{...props}
				{...(passThrough ? { permissions: payload.permissions } : {})}
			/>
		);
	};

"use server";

import { AuditLogTable } from "./AuditLogTable";

export default async function AuditLogs() {
	return (
		<>
			<AuditLogTable />
		</>
	);
}

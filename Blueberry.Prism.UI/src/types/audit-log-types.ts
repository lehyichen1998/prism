export interface AuditLog {
	id: string;
	userName: string | null;
	actionType: string;
	targetType: string | null;
	actionLog: Record<string, any> | null;
	timestamp: string;
}

export interface AuditLogResponse {
	data: AuditLog[];
	total: number;
}

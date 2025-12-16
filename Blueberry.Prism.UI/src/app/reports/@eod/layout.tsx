import { withRequirePermission } from "@/components/withRequirePermission";

function Layout({ children }: { children: React.ReactNode }) {
	return <>{children}</>;
}

export default withRequirePermission(Layout, ["reports:eod:view"]);

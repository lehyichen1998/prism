import { withRequirePermission } from "@/components/withRequirePermission";

function Layout({ children }: { children: React.ReactNode }) {
	return <div className="w-full overflow-y-auto">{children}</div>;
}

export default withRequirePermission(Layout, ["liquidities:dashboard:view"]);

import { useEffect, useState } from "react";

const isoDate = /^\d{4}-\d{2}-\d{2}T/;

function toTitle(key) {
    return key.replace(/([A-Z])/g, " $1").replace(/^./, (c) => c.toUpperCase());
}

function renderValue(value) {
    if (value === null || value === undefined || value === "") return "-";
    if (typeof value === "boolean") return value ? "Yes" : "No";
    if (typeof value === "string" && isoDate.test(value))
        return new Date(value).toLocaleString();
    if (typeof value === "object") return JSON.stringify(value);
    return String(value);
}


function AdminTablePage({ title, fetcher, emptyText }) {
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let cancelled = false;

        fetcher()
            .then((data) => {
                if (!cancelled) setRows(Array.isArray(data) ? data : []);
            })
            .catch((err) => {
                if (!cancelled) setError(err.message);
            })
            .finally(() => {
                if (!cancelled) setLoading(false);
            });

        return () => {
            cancelled = true;
        };
    }, [fetcher]);

    const columns =
        rows.length > 0
            ? Object.keys(rows[0]).filter((key) => !Array.isArray(rows[0][key]))
            : [];

    return (
        <div>
            <h1 className="text-3xl font-bold tracking-tight">{title}</h1>

            {loading && <p className="mt-8 text-slate-500">Loading...</p>}

            {error && (
                <p role="alert" className="mt-8 text-red-600">
                    {error}
                </p>
            )}

            {!loading && !error && rows.length === 0 && (
                <p className="mt-8 text-slate-500">{emptyText}</p>
            )}

            {rows.length > 0 && (
                <div className="mt-8 overflow-x-auto rounded-xl border border-slate-200">
                    <table className="w-full text-left text-sm">
                        <thead className="bg-slate-50 text-slate-600">
                            <tr>
                                {columns.map((col) => (
                                    <th key={col} className="whitespace-nowrap px-4 py-3 font-semibold">
                                        {toTitle(col)}
                                    </th>
                                ))}
                            </tr>
                        </thead>
                        <tbody>
                            {rows.map((row, i) => (
                                <tr key={row.id ?? i} className="border-t border-slate-200">
                                    {columns.map((col) => (
                                        <td
                                            key={col}
                                            title={renderValue(row[col])}
                                            className="max-w-[200px] truncate px-4 py-3"
                                        >
                                            {renderValue(row[col])}
                                        </td>
                                    ))}
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}
        </div>
    );
}

export default AdminTablePage;
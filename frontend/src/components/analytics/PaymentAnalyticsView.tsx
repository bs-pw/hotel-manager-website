import { useEffect, useState } from 'react';
import { Table, Container } from 'react-bootstrap';
import { Bar } from 'react-chartjs-2';
import {
    Chart as ChartJS,
    CategoryScale,
    LinearScale,
    BarElement,
    Title,
    Tooltip,
    Legend,
    ChartOptions
} from 'chart.js';
import { getPaymentAnalytics, PaymentAnalytics } from '../../services/api';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const PaymentAnalyticsView = () => {
    const [data, setData] = useState<PaymentAnalytics[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            try {
                const result = await getPaymentAnalytics();
                setData(result);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch');
                setLoading(false);
                console.error(err);
            }
        };

        fetchData();
    }, []);

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const labelsSet = new Set<string>();
    const methodsMap = new Map<number, string>();
    const dataMap = new Map<string, Map<number, number>>();

    for (const entry of data) {
        const dateKey = `${entry.year}-${String(entry.month).padStart(2, '0')}`;
        labelsSet.add(dateKey);
        if (entry.paymentMethod) {
            methodsMap.set(entry.paymentMethod.methodId, entry.paymentMethod.methodName);
        }
        if (!dataMap.has(dateKey)) {
            dataMap.set(dateKey, new Map());
        }
        dataMap.get(dateKey)!.set(entry.paymentMethod?.methodId ?? 0, entry.totalRevenue);
    }

    const labels = Array.from(labelsSet).sort();
    const methodIds = Array.from(methodsMap.keys()).sort();

    const datasets = methodIds.map((methodId, idx) => ({
        label: methodsMap.get(methodId) ?? `Method ${methodId}`,
        data: labels.map(label => dataMap.get(label)?.get(methodId) ?? 0),
        backgroundColor: `hsl(${(idx * 60) % 360}, 70%, 60%)`
    }));

    const chartData = {
        labels,
        datasets
    };

    const chartOptions: ChartOptions<'bar'> = {
        responsive: true,
        plugins: {
            legend: {
                position: 'top',
                labels: {
                    color: "#000"
                }
            },
            title: {
                display: true,
                text: 'Payment Analytics Overview',
                color: "#000"
            }
        },
        scales: {
            x: {
                grid: {
                    color: '#000'
                },
                ticks: {
                    color: '#000'
                }
            },
            y: {
                grid: {
                    color: '#000'
                },
                ticks: {
                    color: '#000'
                }
            }
        }
    };

    return (
        <Container className="mt-4">
            <h2>Payment Analytics Table</h2>
            <Table striped bordered hover>
                <thead>
                    <tr>
                        <th>Year</th>
                        <th>Month</th>
                        <th>Payment Method</th>
                        <th>Transactions</th>
                        <th>Total Revenue</th>
                        <th>Avg. Transaction Value</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((entry, idx) => (
                        <tr key={idx}>
                            <td>{entry.year}</td>
                            <td>{entry.month}</td>
                            <td>{entry.paymentMethod?.methodName ?? entry.paymentMethodId}</td>
                            <td>{entry.transactionCount}</td>
                            <td>{entry.totalRevenue}</td>
                            <td>{entry.averageTransactionValue}</td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            <h2 className="mt-5">Payment Analytics Chart</h2>
            <Bar data={chartData} options={chartOptions} />
        </Container>
    );
};

export default PaymentAnalyticsView;
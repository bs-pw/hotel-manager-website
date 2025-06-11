import React, { useEffect, useState } from 'react';
import { Table, Container } from 'react-bootstrap';
import { useNavigate } from 'react-router-dom';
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
import { getPaymentAnalytics, getPaymentMethods, PaymentAnalytics, PaymentMethod } from '../../services/api';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const PaymentAnalyticsView = () => {
    const [data, setData] = useState<PaymentAnalytics[]>([]);
    const [paymentMethods, setPaymentMethods] = useState<PaymentMethod[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            try {
                const result = await getPaymentAnalytics();
                const pM = await getPaymentMethods();
                setLoading(false);
                setData(result);
                setPaymentMethods(pM);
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

    const chartData = (() => {
        const labelsSet = new Set<string>();
        const methodsSet = new Set<number>();
        const dataMap = new Map<string, Map<number, number>>();

        for (const entry of data) {
            const dateKey = `${entry.year}-${String(entry.month).padStart(2, '0')}`;
            labelsSet.add(dateKey);
            methodsSet.add(entry.paymentMethodMethodId);

            if (!dataMap.has(dateKey)) {
                dataMap.set(dateKey, new Map());
            }

            dataMap.get(dateKey)!.set(entry.paymentMethodMethodId, entry.totalRevenue);
        }

        const labels = Array.from(labelsSet).sort();
        const methodIds = Array.from(methodsSet).sort();

        const datasets = methodIds.map((methodId, idx) => {
            const method = paymentMethods.find(pm => pm.methodId === methodId);
            return {
                label: method ? method.methodName : `Method ${methodId}`,
                data: labels.map(
                    (label) => dataMap.get(label)?.get(methodId) ?? 0
                ),
                backgroundColor: `hsl(${(idx * 60) % 360}, 70%, 60%)`
            };
        });

        return {
            labels,
            datasets
        };
    })();


    const chartOptions: ChartOptions<'bar'> = {
        responsive: true,
        plugins: {
            legend: {
                position: 'top'
            },
            title: {
                display: true,
                text: 'Payment Analytics Overview'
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
                        <th>Payment Method ID</th>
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
                            <td>{entry.paymentMethodMethodId}</td>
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

import { useEffect, useState } from 'react';
import { getPriceAnalytics, PriceAnalytics } from '../../services/api';
import { Container, Table } from 'react-bootstrap';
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
import { Bar } from 'react-chartjs-2';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const RoomPriceAnalyticsView = () => {
    const [data, setData] = useState<PriceAnalytics[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            try {
                const result = await getPriceAnalytics();
                setData(result);
                setLoading(false);
            } catch (err) {
                console.error('Failed to fetch room price analytics:', err);
                setError('Failed to fetch amenities');
                setLoading(false);
            }
        }
        fetchData();
    }, []);

    if (loading) {
        return <div>Loading amenities...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    if (data.length === 0) {
        return <div>No data available for room price analytics.</div>;
    }

    const generateChartData = (metric: 'min' | 'max', title: string) => {
        const labelsSet = new Set<string>();
        const roomTypeSet = new Set<string>();
        const priceMap = new Map<string, Map<string, { min: number; max: number }>>();

        for (const entry of data) {
            // Use year and month instead of datePeriod
            const date = `${entry.year}-${String(entry.month).padStart(2, '0')}`;
            const roomTypeName = entry.roomType?.name || `Room ${entry.roomTypeId}`;
            labelsSet.add(date);
            roomTypeSet.add(roomTypeName);

            if (!priceMap.has(date)) {
                priceMap.set(date, new Map());
            }

            priceMap.get(date)!.set(roomTypeName, {
                min: entry.minPrice,
                max: entry.maxPrice
            });
        }

        const labels = Array.from(labelsSet).sort();
        const roomTypes = Array.from(roomTypeSet).sort();

        const datasets = roomTypes.map((roomType, idx) => ({
            label: `${roomType}`,
            data: labels.map(
                (label) => priceMap.get(label)?.get(roomType)?.[metric] ?? 0
            ),
            backgroundColor: `hsl(${(idx * 60) % 360}, 70%, 60%)`
        }));

        return {
            title,
            data: {
                labels,
                datasets
            }
        };
    };

    const minChart = generateChartData('min', 'Minimum Room Price');
    const maxChart = generateChartData('max', 'Maximum Room Price');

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
            <h2>Room Price Table</h2>
            <Table striped bordered hover>
                <thead>
                    <tr>
                        <th>Year</th>
                        <th>Month</th>
                        <th>Room Type</th>
                        <th>Min Price</th>
                        <th>Max Price</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((entry, idx) => (
                        <tr key={idx}>
                            <td>{entry.year}</td>
                            <td>{entry.month}</td>
                            <td>{entry.roomType?.name || `Room ${entry.roomTypeId}`}</td>
                            <td>{entry.minPrice}</td>
                            <td>{entry.maxPrice}</td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            <h2 className="mt-5">Room Price Charts</h2>

            <h5 className="mt-5">{minChart.title}</h5>
            <Bar data={minChart.data} options={chartOptions} />

            <h5 className="mt-5">{maxChart.title}</h5>
            <Bar data={maxChart.data} options={chartOptions} />

        </Container>
    );
}

export default RoomPriceAnalyticsView
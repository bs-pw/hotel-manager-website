import React, { useEffect, useState } from 'react';
import { PriceAnalytics } from '../../services/api';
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

    useEffect(() => {
        // Przykładowe dane
        const mockData: PriceAnalytics[] = [
            {
                year: 0,
                month: 0,
                roomTypeId: 1,
                datePeriod: '2025-06-11T00:00:00Z',
                avgPrice: 200,
                minPrice: 150,
                maxPrice: 250,
                roomType: {
                    id: 1,
                    name: 'Standard',
                    hotelId: 0,
                    hotel: {
                        id: 0,
                        name: 'Hotel ABC',
                        category: '',
                        country: '',
                        address: '',
                        checkInTime: '',
                        phoneNumber: '',
                        email: '',
                    },
                    capacity: 2,
                    roomStandardId: 0,
                    roomStandard: {
                        id: 0,
                        name: '',
                        description: ''
                    }
                }
            },
            {
                year: 0,
                month: 0,
                roomTypeId: 2,
                datePeriod: '2025-06-11T00:00:00Z',
                avgPrice: 300,
                minPrice: 250,
                maxPrice: 350,
                roomType: {
                    id: 2,
                    name: 'Deluxe',
                    hotelId: 0,
                    hotel: {
                        id: 0,
                        name: 'Hotel ABC',
                        category: '',
                        country: '',
                        address: '',
                        checkInTime: '',
                        phoneNumber: '',
                        email: '',
                    },
                    capacity: 3,
                    roomStandardId: 0,
                    roomStandard: {
                        id: 0,
                        name: '',
                        description: ''
                    }
                }
            }
        ];
        setData(mockData);
    }, []);

    const generateChartData = (metric: 'avg' | 'min' | 'max', title: string) => {
        const labelsSet = new Set<string>();
        const roomTypeSet = new Set<string>();
        const priceMap = new Map<string, Map<string, { avg: number; min: number; max: number }>>();

        for (const entry of data) {
            const date = entry.datePeriod.slice(0, 10);
            const roomTypeName = entry.roomType?.name || `Room ${entry.roomTypeId}`;
            labelsSet.add(date);
            roomTypeSet.add(roomTypeName);

            if (!priceMap.has(date)) {
                priceMap.set(date, new Map());
            }

            priceMap.get(date)!.set(roomTypeName, {
                avg: entry.avgPrice,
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

    const avgChart = generateChartData('avg', 'Average Room Price');
    const minChart = generateChartData('min', 'Minimum Room Price');
    const maxChart = generateChartData('max', 'Maximum Room Price');

    const chartOptions: ChartOptions<'bar'> = {
        responsive: true,
        plugins: {
            legend: {
                position: 'top'
            }
        }
    };


    return (
        <Container className="mt-4">
            <h2>Room Price Table</h2>
            <Table striped bordered hover>
                <thead>
                    <tr>
                        <th>Date</th>
                        <th>Room Type</th>
                        <th>Avg Price</th>
                        <th>Min Price</th>
                        <th>Max Price</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((entry, idx) => (
                        <tr key={idx}>
                            <td>{entry.datePeriod.slice(0, 10)}</td>
                            <td>{entry.roomType?.name || `Room ${entry.roomTypeId}`}</td>
                            <td>{entry.avgPrice}</td>
                            <td>{entry.minPrice}</td>
                            <td>{entry.maxPrice}</td>
                        </tr>
                    ))}
                </tbody>
            </Table>

            <h2 className="mt-5">Room Price Charts</h2>

            <h5 className="mt-4">{avgChart.title}</h5>
            <Bar data={avgChart.data} options={chartOptions} />

            <h5 className="mt-5">{minChart.title}</h5>
            <Bar data={minChart.data} options={chartOptions} />

            <h5 className="mt-5">{maxChart.title}</h5>
            <Bar data={maxChart.data} options={chartOptions} />

        </Container>
    );
}

export default RoomPriceAnalyticsView
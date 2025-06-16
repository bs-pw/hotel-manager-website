import { useState } from "react";
import { Row, Col, Nav } from "react-bootstrap";
import PaymentAnalyticsView from "../../components/analytics/PaymentAnalyticsView";
import RoomPriceAnalyticsView from "../../components/analytics/RoomPriceAnalyticsView";

export default function AdminDashboardPage() {
    const [activeTab, setActiveTab] = useState("payment");

    return (
        <div style={{ padding: 32 }}>
            <h1>Admin Dashboard</h1>
            <p>Welcome, admin! Here you can manage users and settings.</p>
            <Nav
                variant="tabs"
                activeKey={activeTab}
                onSelect={(eventKey) => {
                    if (eventKey) setActiveTab(eventKey);
                }}
                className="mb-3"
            >
                <Nav.Item>
                    <Nav.Link eventKey="payment">Payment Analytics</Nav.Link>
                </Nav.Item>
                <Nav.Item>
                    <Nav.Link eventKey="other">Room Price Analytics</Nav.Link>
                </Nav.Item>
            </Nav>
            <Row>
                <Col>
                    {activeTab === "payment" && <PaymentAnalyticsView />}
                    {activeTab === "other" && <RoomPriceAnalyticsView />}
                </Col>
            </Row>
        </div>
    );
}
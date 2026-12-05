namespace DotnetTelemetrySchema;

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;


// use inheritance
public record SystemTelemetryDataPoint : TelemetryDataPoint {
	public required DateTimeOffset ReceivedTimeUtc { get; init; }
	
	public required Double GroundSpeedKmh { get; init; }

	// Use this attribute to override the parameterized constructor
	[JsonConstructor]
	public SystemTelemetryDataPoint() { }

	// Copy constructor mapping the base person
	[SetsRequiredMembers]
	public SystemTelemetryDataPoint(TelemetryDataPoint telemetry, DateTimeOffset systemDateTimeOffset, Double GroundSpeedKmh)
	{
		this.Type = telemetry.Type;
		this.Version = telemetry.Version;
		this.Seq = telemetry.Seq;
		this.TimestampUtc = telemetry.TimestampUtc;
		this.Lat = telemetry.Lat;
		this.Lon = telemetry.Lon;
		this.AltitudeMetres = telemetry.AltitudeMetres;
		this.HeadingDegrees = telemetry.HeadingDegrees;
		this.BatteryVolts = telemetry.BatteryVolts;

		// This is time that the ground receiver sends
		this.ReceivedTimeUtc = systemDateTimeOffset;
		
		this.GroundSpeedKmh = GroundSpeedKmh;
	}

}
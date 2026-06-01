# Chaotic Cupid 

**Chaotic Cupid** is a real-time, distributed Publish-Subscribe (PubSub) application. The system simulates a chaotic matchmaking service where a background server-side process ("Cupid") computes compatibility scores and pushes love letters to connected clients in real-time.

The project is built using **ASP.NET Core SignalR** for persistent bi-directional communication and a **C# Console Application** for the client interface.

---

## Features

* **PubSub Architecture:** Real-time event-driven messaging powered by SignalR WebSockets.
* **Robust Input Validation:** Safe client-side input handling to prevent empty values, invalid types, or negative numbers.


* **Chaotic Matchmaking Algorithm:** Matches are computed using a deterministic score combined with a cryptographically secure random factor:


  * Same Location $\rightarrow$ $+30$ points 


  * Age Gap $\le 2$ years $\rightarrow$ $+20$ points 


  * Chaos Factor $\rightarrow$ $0$ to $100$ points generated via `RandomNumberGenerator` (CSPRNG) 




* **Flow Control & Handshaking:** Clients are locked upon receiving a letter and will not receive new ones until they acknowledge reading the current one.


* **Dynamic Blocking:** Users can dynamically block specific usernames in real-time using the `/block <username>` command.


* **Privacy Guard:** If Cupid delivers a rejection message, the sender's phone number is automatically redacted.



---

## Prerequisites

Before running the application, make sure you have the following installed:

* [.NET 9.0 SDK](https://dotnet.microsoft.com/download) (or newer)
* An IDE like Visual Studio 2022, VS Code, or JetBrains Rider.

---

## How to Run the Application

To fully test the application's capabilities, it is recommended to run **one server** and **at least 3 client instances** simultaneously.

### Step 1: Start the Server

1. Open your terminal/command prompt and navigate to the Server project directory:
```bash
cd src/ChaosKupidon.Server

```


2. Run the server using the .NET CLI:
```bash
dotnet run

```


3. The server will spin up and start listening for SignalR connections (usually at `http://localhost:5261`).



### Step 2: Start Multiple Clients

1. Open a **new, separate terminal window** for each client you want to launch.
2. For each terminal, navigate to the Client project directory:
```bash
cd src/ChaosKupidon.Client

```


3. Run the client instance:
```bash
dotnet run

```


4. Follow the on-screen console prompts to register a user by entering a username, city, age, and phone number.



---

## Testing Scenarios

Once your server and clients are up and running, you can test the core requirements manually:

1. **Validation Check:** Try entering negative numbers for age or leaving inputs blank during registration. The client will intercept these and prompt you again safely.


2. **Matchmaking Execution:** Register 3 users (e.g., Ana, Bojan, Cole). Set Ana and Bojan to have the same city and close ages. Notice how Cupid favors sending Bojan's letters to Ana due to the $+50$ point baseline advantage.


3. **Flow Control (The Enter Lock):** When a client receives a letter, **do not press anything**. Wait for the Cupid timer to tick again. Notice that this specific client is skipped by the server until `ENTER` is pressed.


4. **Privacy/Rejection Check:** Wait until a client receives the message *"Nisam zainteresovan/a za upoznavanje."*. Verify that the `Phone` field is completely hidden from the console output.


5. **Blocking System:** In a client console, type `/block <username>`. The server will immediately process this, ensuring that the blocked user's letters will never be delivered to that client again.



---

## Architecture Details

* **`CupidService` (Singleton):** Lives for the duration of the server runtime. It maintains the in-memory registry of active connections, manages a thread-safe `lock` over data structures to prevent race conditions, and hosts the background `Timer` loop.


* **`CupidHub` (Transient):** Acts as the SignalR communication gateway, mapping infrastructure-level network events (`ConnectionId`) to our core domain models.
* **`Person` (Model):** Encapsulates client metadata, flow control flags (`IsWaitingForConfirmation`), and an optimized `HashSet<string>` for instantaneous $O(1)$ block-list lookups.

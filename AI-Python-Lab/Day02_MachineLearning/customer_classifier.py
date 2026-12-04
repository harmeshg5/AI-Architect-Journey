
import pandas as pd

from sklearn.model_selection import train_test_split
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import accuracy_score, classification_report


# 1. Create a small training dataset.
data = {
    "message": [
        "I forgot my password",
        "I cannot log into my account",
        "Please help me reset my password",
        "My account login is not working",
        "My payment was declined",
        "My credit card payment failed",
        "I was charged twice",
        "The transaction did not go through",
        "Where is my delivery",
        "My package has not arrived",
        "The shipment is delayed",
        "When will my order be delivered",
        "I want to return my product",
        "Please refund my money",
        "I received a damaged product",
        "I want to cancel my purchase",
        "How do I change my account password",
        "I cannot access my profile",
        "Why was my transaction rejected",
        "My card was charged incorrectly",
        "My order is still in transit",
        "The courier has not delivered my package",
        "I need a refund for my purchase",
        "Please return the money to my account",
        "I am locked out of my account",
        "The sign-in page keeps rejecting my credentials",
        "I cannot verify my identity to log in",
        "An unfamiliar charge appeared on my bank statement",
        "Checkout freezes after I select a payment method",
        "Can I split the cost between two cards?",
        "The tracking page says my parcel was delivered, but I cannot find it",
        "Could you leave my next order with the building concierge?",
        "Can I update the delivery address after the order has shipped?",
        "How long until the money returns after I cancel an order?",
        "The replacement is unsuitable; please reimburse me",
        "Please refund the delivery fee because my order arrived late"
    ],
    "category": [
        "Account Access",
        "Account Access",
        "Account Access",
        "Account Access",
        "Payment",
        "Payment",
        "Payment",
        "Payment",
        "Delivery",
        "Delivery",
        "Delivery",
        "Delivery",
        "Refund",
        "Refund",
        "Refund",
        "Refund",
        "Account Access",
        "Account Access",
        "Payment",
        "Payment",
        "Delivery",
        "Delivery",
        "Refund",
        "Refund",
        "Account Access",
        "Account Access",
        "Account Access",
        "Payment",
        "Payment",
        "Payment",
        "Delivery",
        "Delivery",
        "Delivery",
        "Refund",
        "Refund",
        "Refund"
    ]
}

df = pd.DataFrame(data)

print("Training dataset:")
print(df.head())

print("\nCategory distribution:")
print(df["category"].value_counts())


# 2. Separate features and labels.
X = df["message"]
y = df["category"]


# 3. Split the dataset into training and test sets.
X_train, X_test, y_train, y_test = train_test_split(
    X,
    y,
    test_size=0.25,
    random_state=42,
    stratify=y
)


# 4. Convert text into numerical features.
vectorizer = TfidfVectorizer(
    lowercase=True,
    ngram_range=(1, 2)
)

X_train_vectors = vectorizer.fit_transform(X_train)
X_test_vectors = vectorizer.transform(X_test)


# 5. Create and train the model.
model = LogisticRegression(max_iter=1000)

model.fit(X_train_vectors, y_train)


# 6. Evaluate the model on test data.
predictions = model.predict(X_test_vectors)

accuracy = accuracy_score(y_test, predictions)

print("\nModel accuracy:")
print(f"{accuracy:.2%}")

print("\nClassification report:")
print(classification_report(
    y_test,
    predictions,
    zero_division=0
))


# 7. Predict categories for new customer messages.
new_messages = [
    "I cannot sign into my profile",
    "The bank rejected my payment",
    "My courier has not arrived",
    "I want to get my money returned",
    "My account is locked",
    "I was billed for the same order twice"
]

new_vectors = vectorizer.transform(new_messages)
new_predictions = model.predict(new_vectors)

print("\nNew predictions:")

for message, prediction in zip(new_messages, new_predictions):
    print(f"Message: {message}")
    print(f"Predicted category: {prediction}")
    print("-" * 40)

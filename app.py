from flask import Flask, render_template, request, redirect

app = Flask(__name__)

todos = []

@app.route("/")
def home():
    return render_template("home.html")


@app.route("/todo", methods=["GET", "POST"])
def todo():

    if request.method == "POST":
        task = request.form["task"]

        todos.append({
            "text": task,
            "done": False
        })

        return redirect("/todo")

    return render_template("todo.html", todos=todos)


@app.route("/complete/<int:index>")
def complete(index):

    todos[index]["done"] = not todos[index]["done"]

    return redirect("/todo")


@app.route("/delete/<int:index>")
def delete(index):

    todos.pop(index)

    return redirect("/todo")


@app.route("/about")
def about():
    return render_template("about.html")


if __name__ == "__main__":
    app.run(debug=True)
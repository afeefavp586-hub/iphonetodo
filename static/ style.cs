*{
margin:0;
padding:0;
box-sizing:border-box;
font-family:Arial,sans-serif;
}

body{
background:#f5f5f7;
color:#1d1d1f;
}

nav{
display:flex;
justify-content:space-between;
align-items:center;
padding:20px 60px;
background:white;
box-shadow:0 2px 10px rgba(0,0,0,.1);
}

nav a{
text-decoration:none;
color:black;
margin-left:20px;
font-weight:bold;
}

.hero{
display:flex;
justify-content:space-around;
align-items:center;
padding:80px;
}

.hero img{
width:300px;
}

.hero h1{
font-size:60px;
margin-bottom:20px;
}

.hero p{
font-size:22px;
margin-bottom:30px;
color:gray;
}

.btn{
background:#0071e3;
color:white;
padding:15px 30px;
text-decoration:none;
border-radius:40px;
}

.container{
width:70%;
margin:auto;
margin-top:40px;
}

form{
display:flex;
gap:15px;
margin-bottom:30px;
}

input{
flex:1;
padding:15px;
border-radius:15px;
border:1px solid #ddd;
}

button{
padding:15px 30px;
background:#0071e3;
border:none;
color:white;
border-radius:15px;
cursor:pointer;
}

.card{
background:white;
padding:20px;
margin-bottom:15px;
border-radius:20px;
display:flex;
justify-content:space-between;
align-items:center;
box-shadow:0 5px 20px rgba(0,0,0,.08);
}

.card a{
text-decoration:none;
background:#0071e3;
color:white;
padding:8px 18px;
border-radius:10px;
margin-left:10px;
}

.done{
text-decoration:line-through;
color:gray;
}

.about{
text-align:center;
padding:60px;
}

.about img{
margin-top:30px;
width:250px;
}
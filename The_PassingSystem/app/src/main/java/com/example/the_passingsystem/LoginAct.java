package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.app.AppCompatDelegate;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.CompoundButton;
import android.widget.EditText;
import android.widget.Switch;
import android.widget.Toast;

import com.example.dbdetails.CDB;
public class LoginAct extends AppCompatActivity {
    CDB db=new CDB();

    EditText username;
    EditText password;
    Button btnLogin,btnCancel;
    AutoCompleteTextView Province_Id;
    Switch aSwitch;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_login);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);

        if(AppCompatDelegate.getDefaultNightMode()==AppCompatDelegate.MODE_NIGHT_YES){
            setTheme(R.style.Theme_DarkThe_PassingSystem);
        }
        else {
            setTheme(R.style.Theme_The_PassingSystem);
        }
        username=(EditText)findViewById(R.id.usernamelogin);
        password=(EditText)findViewById(R.id.passwordlogin);
        btnLogin=(Button)findViewById(R.id.btnLogin);
        btnCancel=(Button)findViewById(R.id.btnRgister);
        Province_Id=(AutoCompleteTextView) findViewById(R.id.AtxtProv);
        aSwitch=(Switch)findViewById(R.id.mode);
        Province_Id.setThreshold(1);


        if(AppCompatDelegate.getDefaultNightMode()==AppCompatDelegate.MODE_NIGHT_YES)
        {
            aSwitch.setChecked(true);
        }
        aSwitch.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton compoundButton, boolean b) {
                if(b){
                    AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_YES);
                    //reset();
                }
                else{
                    AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_NO);
                    //reset();
                }

            }
        });

        ArrayAdapter array2=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectProvinceId());

        Province_Id.setAdapter(array2);

        String U= String.valueOf(username);
        btnLogin.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                //String z="تم التسجيل بنجاح";
                //Intent i=new Intent(LoginAct.this,ActServices.class);
                //startActivity(i);
                CheckLogin checkLogin=new CheckLogin();
                checkLogin.execute("");
            }
        });
        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });
    }

    private void reset() {
        Intent intent=new Intent(getApplicationContext(),LoginAct.class);
        startActivity(intent);
        finish();
    }

    public class CheckLogin extends AsyncTask<String,String,String> {
        String z="";
        Boolean isSuccess=false;
        String U,P,Prov;
        @Override
        protected  void onPreExecute(){}
        @Override
        protected String doInBackground(String... strings) {
            String U=username.getText().toString();
            String P=password.getText().toString();
            String Prov=Province_Id.getText().toString();
            if(U.trim().equals("")||P.trim().equals("")||Prov.trim().equals("")){
                z="ادخل اسم المستخدم وكلمة المرور و المحافظة";
            }
            else {
                if(db.Login(U,P,Prov)==true){
                    z="تم التسجيل بنجاح";
                    Intent i=new Intent(LoginAct.this,ActServices.class);
                    startActivity(i);
                    finish();
                }
                else{
                    z="لم يتم التسجيل";
                }
            }
            return z;
        }
        @Override
        protected void onPostExecute(String r){
            Toast.makeText(LoginAct.this, r, Toast.LENGTH_SHORT).show();
        }
    }

}
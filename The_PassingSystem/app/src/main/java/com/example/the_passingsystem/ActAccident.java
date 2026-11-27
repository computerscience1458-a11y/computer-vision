package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.app.DatePickerDialog;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.DatePicker;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.Toast;

import com.example.dbdetails.CDB;

import java.util.Calendar;

import static java.lang.Integer.parseInt;

public class ActAccident extends AppCompatActivity {
    CDB db=new CDB();
    private AutoCompleteTextView AccType,AccProvince;
    private EditText AccPlace,AccNote;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_accident);

        final Calendar c =Calendar.getInstance();
        final int year=c.get(Calendar.YEAR);
        final int month=c.get(Calendar.MONTH);
        final int day=c.get(Calendar.DAY_OF_MONTH);
        final EditText txtdate=(EditText)findViewById(R.id.editTextDate2);


        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);


        final Intent i1=new Intent(this,ActVehicleDamaged.class);
        final Intent i2=new Intent(this,ActPersonsDamage.class);
        Button btn1=(Button)findViewById(R.id.btnVehiclesData);
        Button btn2=(Button)findViewById(R.id.btnPersonsData);
        Button btn3=(Button)findViewById(R.id.btnCancel1);
        Button btnOk=(Button)findViewById(R.id.btnOk4);

        AccType=(AutoCompleteTextView) findViewById(R.id.AtxtAccType);
        AccPlace=(EditText)findViewById(R.id.etAPlace);
        AccProvince=(AutoCompleteTextView) findViewById(R.id.AtxtPNum1);
        AccNote=(EditText)findViewById(R.id.etANote);
        AccType.setThreshold(1);
        AccProvince.setThreshold(1);

        ArrayAdapter array=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.AccidentType());

        AccType.setAdapter(array);
        ArrayAdapter array1=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectProvinceId());
        AccProvince.setAdapter(array1);

        btn1.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                startActivity(i1);
            }
        });

        btn2.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                startActivity(i2);
            }
        });

        btn3.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });

        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                btn1.setVisibility(View.GONE);
                btn2.setVisibility(View.GONE);

                String AccT=AccType.getText().toString(),AcPr=AccProvince.getText().toString();
                String AccDT=txtdate.getText().toString(),AccP=AccPlace.getText().toString(),AccN=AccNote.getText().toString();

                if(AccT.trim().equals("")||AcPr.trim().equals("")||AccDT.trim().equals("")||AccP.trim().equals("")){
                    Toast.makeText(ActAccident.this, "يجب عليك ادخال جميع البيانات بشكل صحيح", Toast.LENGTH_SHORT).show();
                }
                else {
                    boolean resulte=db.InsertAccident(AccDT,AccT,AccP,AcPr,AccN);
                    if(resulte==true){
                        Toast.makeText(ActAccident.this,"تم الاضافة",Toast.LENGTH_SHORT).show();
                        btn1.setVisibility(View.VISIBLE);
                        btn2.setVisibility(View.VISIBLE);
                    }
                    else
                        Toast.makeText(ActAccident.this,"Error",Toast.LENGTH_SHORT).show();

                }
            }
        });

        txtdate.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                DatePickerDialog datePicker=new DatePickerDialog(ActAccident.this, new DatePickerDialog.OnDateSetListener() {
                    @Override
                    public void onDateSet(DatePicker datePicker, int year, int  monthOfYear, int dayOfMonth) {
                        monthOfYear+=1;
                        txtdate.setText(year+"-"+monthOfYear+"-"+dayOfMonth);
                    }
                },year,month,day);
                datePicker.setTitle("select date");
                datePicker.show();
            }
        });

    }


}
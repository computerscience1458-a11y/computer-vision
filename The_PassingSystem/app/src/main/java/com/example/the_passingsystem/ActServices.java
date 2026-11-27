package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;

import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.widget.Button;

public class ActServices extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_services);
        final Intent i1=new Intent(this,ActViolation2.class);
        final Intent i2=new Intent(this,ActAccident.class);
        final Intent i3=new Intent(this,ActVehicleData.class);
        final Intent i4=new Intent(this,ActLicenseData.class);
        final Intent i5=new Intent(this,ActCheckUp.class);

        Button btn1=(Button)findViewById(R.id.btnViolation);
        Button btn2=(Button)findViewById(R.id.btnAccident);
        Button btn3=(Button)findViewById(R.id.btnVehicleData);
        Button btn4=(Button)findViewById(R.id.btnLicense);
        Button btn5=(Button)findViewById(R.id.btnVRequest);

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
                startActivity(i3);
            }
        });

        btn4.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                startActivity(i4);
            }
        });

        btn5.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                startActivity(i5);
            }
        });
    }
}
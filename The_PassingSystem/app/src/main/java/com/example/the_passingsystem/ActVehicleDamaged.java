package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.Adapter;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.Toast;

import com.example.dbdetails.CDB;

import java.util.concurrent.atomic.AtomicBoolean;

import static java.lang.Integer.parseInt;

public class ActVehicleDamaged extends AppCompatActivity {
    CDB db=new CDB();

    private AutoCompleteTextView VId;
    private EditText Dsize;
    private EditText Notice;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_vehicle_damaged);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);

        Button btnCancel=(Button)findViewById(R.id.btnCancel2);
        Button btnOk=(Button)findViewById(R.id.btnOk2);
        VId=(AutoCompleteTextView) findViewById(R.id.AtxtVnum2);
        Dsize=(EditText)findViewById(R.id.etDamagSize);
        Notice=(EditText)findViewById(R.id.etVNotic);
        VId.setThreshold(1);

        ArrayAdapter array=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectVehicleID());

        VId.setAdapter(array);

        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });

        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                int V=parseInt(VId.getText().toString());
                String DS=Dsize.getText().toString(),DN=Notice.getText().toString();

                if(V==0||DS.trim().equals("")||DN.trim().equals("")){
                    Toast.makeText(ActVehicleDamaged.this, "يجب عليك ادخال جميع البيانات بشكل صحيح", Toast.LENGTH_SHORT).show();
                }
                else {
                    boolean resulte=db.InsertDamagedVehicle(V,DS,DN);
                    if(resulte==true)
                        Toast.makeText(ActVehicleDamaged.this,"تم الاضافة",Toast.LENGTH_SHORT).show();
                    else
                        Toast.makeText(ActVehicleDamaged.this,"Error",Toast.LENGTH_SHORT).show();

                }

            }
        });


    }
}
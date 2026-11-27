package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import com.example.dbdetails.CDB;

import static java.lang.Integer.parseInt;

public class ActPersonsDamage extends AppCompatActivity {
    CDB db=new CDB();
    EditText DName;
    EditText DHealthy;
    EditText DPhone;
    EditText DAddress;
    EditText DNotice;

    @Override
    protected void onCreate(Bundle savedInstanceState) {

        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_persons_damage);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);

        DName=(EditText)findViewById(R.id.etDamagedName);
        DHealthy=(EditText)findViewById(R.id.etHealthyState);
        DPhone=(EditText)findViewById(R.id.etPhoneNum);
        DAddress=(EditText)findViewById(R.id.etAddress);
        DNotice=(EditText)findViewById(R.id.etANotic1);
        Button btnOk=(Button)findViewById(R.id.btnOk3) ;
        Button btnCancel=(Button)findViewById(R.id.btnCancel3);

        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {

                String DN=DName.getText().toString(),DH=DHealthy.getText().toString(),DA=DAddress.getText().toString(),DNO=DNotice.getText().toString();
                int DP=parseInt(DPhone.getText().toString());

                if(DN.trim().equals("")||DH.trim().equals("")||DA.trim().equals("")||DP==0||DNO.trim().equals("")){
                    Toast.makeText(ActPersonsDamage.this,"يجب عليك ادخال جميع البيانات بشكل صحيح",Toast.LENGTH_SHORT).show();
                  }
                else
                {
                    boolean resulte=db.InsertDamagedPeople(DN,DH,DP,DA,DNO);
                    if(resulte==true)
                        Toast.makeText(ActPersonsDamage.this,"تم الاضافة",Toast.LENGTH_SHORT).show();
                    else
                        Toast.makeText(ActPersonsDamage.this,"Error",Toast.LENGTH_SHORT).show();

                }
            }
        });

        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });

    }
}
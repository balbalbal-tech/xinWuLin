# Bounded decoded slice; enclosing FDE 5afb1a..5b4483; not a full function
  5b0895:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b089c:	8b 85 f8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x208]
  5b08a2:	b9 01 00 00 00       	mov    ecx,0x1
  5b08a7:	89 c2                	mov    edx,eax
  5b08a9:	be 02 00 00 00       	mov    esi,0x2
  5b08ae:	48 89 df             	mov    rdi,rbx
  5b08b1:	e8 2a a3 05 00       	call   60abe0
  5b08b6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b08c3:	be 02 00 00 00       	mov    esi,0x2
  5b08c8:	48 89 c7             	mov    rdi,rax
  5b08cb:	e8 6a 3f f2 ff       	call   4d483a
  5b08d0:	89 c3                	mov    ebx,eax
  5b08d2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08d9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b08df:	be 01 00 00 00       	mov    esi,0x1
  5b08e4:	48 89 c7             	mov    rdi,rax
  5b08e7:	e8 4e 3f f2 ff       	call   4d483a
  5b08ec:	39 c3                	cmp    ebx,eax
  5b08ee:	0f 9f c0             	setg   al
  5b08f1:	84 c0                	test   al,al
  5b08f3:	74 3c                	je     5b0931
  5b08f5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08fc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0902:	be 01 00 00 00       	mov    esi,0x1
  5b0907:	48 89 c7             	mov    rdi,rax
  5b090a:	e8 2b 3f f2 ff       	call   4d483a
  5b090f:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0916:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b091d:	b9 00 00 00 00       	mov    ecx,0x0
  5b0922:	89 c2                	mov    edx,eax
  5b0924:	be 02 00 00 00       	mov    esi,0x2
  5b0929:	48 89 df             	mov    rdi,rbx
  5b092c:	e8 af a2 05 00       	call   60abe0
  5b0931:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0938:	8b 80 24 0f 00 00    	mov    eax,DWORD PTR [rax+0xf24]
  5b093e:	83 f8 01             	cmp    eax,0x1
  5b0941:	0f 85 df 00 00 00    	jne    5b0a26
  5b0947:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b094e:	8b 80 5c 0f 00 00    	mov    eax,DWORD PTR [rax+0xf5c]
  5b0954:	8d 50 01             	lea    edx,[rax+0x1]
  5b0957:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b095e:	89 90 5c 0f 00 00    	mov    DWORD PTR [rax+0xf5c],edx
  5b0964:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b096b:	8b 90 5c 0f 00 00    	mov    edx,DWORD PTR [rax+0xf5c]
  5b0971:	48 8b 05 50 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb50]        # 1e8e4c8
  5b0978:	8b 80 84 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f84]
  5b097e:	01 c0                	add    eax,eax
  5b0980:	39 c2                	cmp    edx,eax
  5b0982:	0f 85 28 02 00 00    	jne    5b0bb0
  5b0988:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
